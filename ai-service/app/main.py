import pika
import json
import logging
import sys
from minio import Minio
import requests
import io

from app.config import (
    RABBITMQ_HOST, RABBITMQ_PORT, RABBITMQ_USER, RABBITMQ_PASS,
    MINIO_ENDPOINT, MINIO_ACCESS_KEY, MINIO_SECRET_KEY, MINIO_BUCKET,
    DOCUMENT_SERVICE_URL
)
from app.ocr_processor import OCRProcessor
from app.prescription_extractor import PrescriptionExtractor

# Configure logging
logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s'
)
logger = logging.getLogger(__name__)

class DocumentProcessingService:
    def __init__(self):
        self.ocr_processor = OCRProcessor()
        self.prescription_extractor = PrescriptionExtractor()

        # Initialize MinIO client
        self.minio_client = Minio(
            MINIO_ENDPOINT,
            access_key=MINIO_ACCESS_KEY,
            secret_key=MINIO_SECRET_KEY,
            secure=False
        )

        # Initialize RabbitMQ connection
        credentials = pika.PlainCredentials(RABBITMQ_USER, RABBITMQ_PASS)
        parameters = pika.ConnectionParameters(
            host=RABBITMQ_HOST,
            port=RABBITMQ_PORT,
            credentials=credentials
        )
        self.connection = pika.BlockingConnection(parameters)
        self.channel = self.connection.channel()

        # Declare exchange and queue for DocumentUploadedEvent
        self.channel.exchange_declare(
            exchange='healthcare.events',
            exchange_type='topic',
            durable=True
        )

        result = self.channel.queue_declare(queue='', exclusive=True)
        self.queue_name = result.method.queue

        self.channel.queue_bind(
            exchange='healthcare.events',
            queue=self.queue_name,
            routing_key='documentuploaded'
        )

        logger.info("Document Processing Service initialized")

    def download_document_from_minio(self, storage_path: str) -> bytes:
        """Download document from MinIO"""
        try:
            response = self.minio_client.get_object(MINIO_BUCKET, storage_path)
            data = response.read()
            response.close()
            response.release_conn()
            logger.info(f"Downloaded {len(data)} bytes from MinIO: {storage_path}")
            return data
        except Exception as e:
            logger.error(f"Failed to download from MinIO: {e}")
            raise

    def update_document_status(self, document_id: str, status: str, extracted_data: dict, confidence: float):
        """Update document status via Document Service API"""
        try:
            url = f"{DOCUMENT_SERVICE_URL}/api/documents/{document_id}"
            payload = {
                "status": status,
                "extractedData": json.dumps(extracted_data),
                "confidenceScore": confidence
            }

            response = requests.patch(url, json=payload)
            response.raise_for_status()
            logger.info(f"Updated document {document_id} status to {status}")

        except Exception as e:
            logger.error(f"Failed to update document status: {e}")

    def publish_processing_complete_event(self, document_id: str, patient_id: str, status: str, extracted_data: dict, confidence: float):
        """Publish DocumentProcessingCompleteEvent to RabbitMQ"""
        try:
            event_data = {
                "DocumentId": document_id,
                "PatientId": patient_id,
                "Status": status,
                "ExtractedData": json.dumps(extracted_data),
                "ConfidenceScore": confidence,
                "EventId": str(__import__('uuid').uuid4()),
                "CreatedAt": "2025-10-18T00:00:00Z"
            }

            self.channel.basic_publish(
                exchange='healthcare.events',
                routing_key='documentprocessingcomplete',
                body=json.dumps(event_data),
                properties=pika.BasicProperties(
                    delivery_mode=2,  # make message persistent
                    content_type='application/json'
                )
            )

            logger.info(f"Published DocumentProcessingCompleteEvent for {document_id}")

        except Exception as e:
            logger.error(f"Failed to publish event: {e}")

    def process_document(self, event_data: dict):
        """Main document processing logic"""
        document_id = event_data.get('DocumentId')
        patient_id = event_data.get('PatientId')
        storage_path = event_data.get('StoragePath')
        file_name = event_data.get('FileName')
        document_type = event_data.get('DocumentType')

        logger.info(f"Processing document: {document_id} - {file_name}")

        try:
            # Download document from MinIO
            document_bytes = self.download_document_from_minio(storage_path)

            # Determine if it's an image file
            is_image = file_name.lower().endswith(('.png', '.jpg', '.jpeg', '.tiff', '.bmp'))

            extracted_data = {}
            confidence = 0.0

            if is_image:
                # Perform OCR
                ocr_text = self.ocr_processor.extract_text_from_image(document_bytes)

                if ocr_text:
                    logger.info(f"OCR extracted {len(ocr_text)} characters")

                    # Extract structured data using LangChain
                    prescription_data = self.prescription_extractor.extract_prescription_data(ocr_text)

                    extracted_data = prescription_data
                    confidence = float(prescription_data.get('confidence', 0.5))
                else:
                    logger.warning("No text extracted from image")
                    extracted_data = {"error": "No text could be extracted"}
                    confidence = 0.0
            else:
                # For non-image files, just store basic info
                extracted_data = {
                    "file_type": "text",
                    "message": "Text extraction not implemented for this file type"
                }
                confidence = 0.5

            # Update document status in database
            status_code = 2 if confidence > 0.5 else 3  # 2=Processed, 3=Failed
            self.update_document_status(document_id, status_code, extracted_data, confidence)

            # Publish processing complete event
            self.publish_processing_complete_event(
                document_id, patient_id, str(status_code), extracted_data, confidence
            )

            logger.info(f"Successfully processed document {document_id}")

        except Exception as e:
            logger.error(f"Error processing document {document_id}: {e}")

            # Update document as failed
            self.update_document_status(document_id, 3, {"error": str(e)}, 0.0)

    def on_message(self, ch, method, properties, body):
        """Callback for RabbitMQ messages"""
        try:
            event_data = json.loads(body)
            logger.info(f"Received DocumentUploadedEvent: {event_data.get('DocumentId')}")

            self.process_document(event_data)

            ch.basic_ack(delivery_tag=method.delivery_tag)

        except Exception as e:
            logger.error(f"Error handling message: {e}")
            ch.basic_nack(delivery_tag=method.delivery_tag, requeue=False)

    def start(self):
        """Start consuming messages from RabbitMQ"""
        logger.info("Starting Document Processing Service...")
        logger.info(f"Listening for DocumentUploadedEvent on queue: {self.queue_name}")

        self.channel.basic_qos(prefetch_count=1)
        self.channel.basic_consume(
            queue=self.queue_name,
            on_message_callback=self.on_message
        )

        try:
            self.channel.start_consuming()
        except KeyboardInterrupt:
            logger.info("Stopping service...")
            self.channel.stop_consuming()
            self.connection.close()

if __name__ == "__main__":
    try:
        service = DocumentProcessingService()
        service.start()
    except Exception as e:
        logger.error(f"Failed to start service: {e}")
        sys.exit(1)
