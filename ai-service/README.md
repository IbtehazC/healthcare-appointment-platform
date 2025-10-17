# AI Document Processing Service

Python-based microservice for processing medical documents using OCR and LangChain.

## Features
- OCR text extraction using Tesseract
- Structured data extraction using LangChain + OpenAI
- RabbitMQ event-driven architecture
- MinIO integration for document storage

## Setup

### 1. Install Tesseract OCR
**Windows:**
```
Download from: https://github.com/UB-Mannheim/tesseract/wiki
Install and add to PATH
```

**Linux:**
```bash
sudo apt-get install tesseract-ocr
```

### 2. Install Python Dependencies
```bash
pip install -r requirements.txt
```

### 3. Configure Environment Variables
Copy `.env.example` to `.env` and set your OpenAI API key:
```bash
cp .env.example .env
# Edit .env and add your OPENAI_API_KEY
```

### 4. Run the Service
```bash
python -m app.main
```

## How It Works
1. Listens for `DocumentUploadedEvent` from RabbitMQ
2. Downloads document from MinIO
3. Performs OCR using Tesseract
4. Extracts structured data using LangChain + GPT-3.5
5. Updates document status via Document Service API
6. Publishes `DocumentProcessingCompleteEvent`

## Testing
Upload a prescription image through the Document Service API:
```bash
curl -X POST http://localhost:5004/api/documents/upload \
  -F "file=@prescription.jpg" \
  -F "patientId=<patient-id>" \
  -F "documentType=0"
```

The AI service will automatically process it!
