import pytesseract
from PIL import Image
import io
import logging

logger = logging.getLogger(__name__)

class OCRProcessor:
    def __init__(self):
        # Set tesseract path if needed (Windows)
        # pytesseract.pytesseract.tesseract_cmd = r'C:\Program Files\Tesseract-OCR\tesseract.exe'
        pass

    def extract_text_from_image(self, image_bytes: bytes) -> str:
        """Extract text from image bytes using Tesseract OCR"""
        try:
            image = Image.open(io.BytesIO(image_bytes))
            text = pytesseract.image_to_string(image)
            logger.info(f"Extracted {len(text)} characters from image")
            return text.strip()
        except Exception as e:
            logger.error(f"OCR extraction failed: {e}")
            return ""

    def extract_text_from_file(self, file_path: str) -> str:
        """Extract text from image file using Tesseract OCR"""
        try:
            image = Image.open(file_path)
            text = pytesseract.image_to_string(image)
            logger.info(f"Extracted {len(text)} characters from {file_path}")
            return text.strip()
        except Exception as e:
            logger.error(f"OCR extraction from {file_path} failed: {e}")
            return ""
