from langchain_openai import ChatOpenAI
from langchain.prompts import ChatPromptTemplate
from langchain.output_parsers import StructuredOutputParser, ResponseSchema
import logging
from app.config import OPENAI_API_KEY

logger = logging.getLogger(__name__)

class PrescriptionExtractor:
    def __init__(self):
        if not OPENAI_API_KEY:
            logger.warning("OPENAI_API_KEY not set - extraction will fail")

        self.llm = ChatOpenAI(
            model="gpt-3.5-turbo",
            temperature=0,
            api_key=OPENAI_API_KEY
        )

        # Define the schema for structured output
        self.response_schemas = [
            ResponseSchema(name="patient_name", description="Name of the patient"),
            ResponseSchema(name="doctor_name", description="Name of the prescribing doctor"),
            ResponseSchema(name="medications", description="List of medications with dosage and frequency"),
            ResponseSchema(name="diagnosis", description="Medical diagnosis or reason for prescription"),
            ResponseSchema(name="date", description="Date of prescription"),
            ResponseSchema(name="instructions", description="Special instructions or notes"),
            ResponseSchema(name="confidence", description="Confidence score 0-1 for the extraction accuracy")
        ]

        self.output_parser = StructuredOutputParser.from_response_schemas(self.response_schemas)

        self.prompt_template = ChatPromptTemplate.from_messages([
            ("system", """You are a medical document processing AI that extracts structured data from prescription text.
Extract the following information accurately. If any field is not present, use null or empty string.
{format_instructions}"""),
            ("human", "Extract structured data from this prescription text:\n\n{prescription_text}")
        ])

    def extract_prescription_data(self, ocr_text: str) -> dict:
        """Extract structured prescription data from OCR text using LangChain"""
        try:
            if not OPENAI_API_KEY:
                logger.error("Cannot extract - OPENAI_API_KEY not configured")
                return {
                    "error": "API key not configured",
                    "raw_text": ocr_text,
                    "confidence": 0.0
                }

            format_instructions = self.output_parser.get_format_instructions()

            chain = self.prompt_template | self.llm | self.output_parser

            result = chain.invoke({
                "prescription_text": ocr_text,
                "format_instructions": format_instructions
            })

            logger.info("Successfully extracted prescription data")
            return result

        except Exception as e:
            logger.error(f"Prescription extraction failed: {e}")
            return {
                "error": str(e),
                "raw_text": ocr_text,
                "confidence": 0.0
            }
