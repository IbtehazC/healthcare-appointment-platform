# Healthcare Appointment Platform

A comprehensive microservices-based healthcare platform with AI-powered document processing capabilities.

## 🎯 Project Overview

This platform enables patients to:
- Book appointments with healthcare professionals
- Browse and search for doctors by specialty
- Upload medical documents (prescriptions, lab results)
- Manage their medical profile and medications
- Get AI-powered data extraction from document uploads with OCR and LangChain

## 🏗️ Architecture

### Microservices Architecture

Built with **Clean Architecture** pattern and **Domain-Driven Design** principles:

```
┌─────────────────┐
│   API Gateway   │ ← YARP Reverse Proxy + SignalR Hub
└────────┬────────┘
         │
    ┌────┴────────────────────────────────┐
    │                                     │
┌───▼────┐  ┌──────────┐  ┌──────────┐  ┌────────┐
│Patient │  │  Doctor  │  │Appointment│ │Document│
│Service │  │ Service  │  │  Service │  │Service │
└───┬────┘  └────┬─────┘  └─────┬────┘  └───┬────┘
    │            │               │            │
    └────────────┴───────┬───────┴────────────┘
                         │
              ┌──────────▼──────────┐
              │    RabbitMQ Bus     │
              └──────────┬──────────┘
                         │
              ┌──────────▼──────────┐
              │  Python AI Service  │ ← OCR + LangChain + OpenAI
              └─────────────────────┘
```

### Backend Services (.NET 9.0)

#### **Patient Service** (Port 5001)
- Patient CRUD operations
- Medical history management
- Medication tracking
- PostgreSQL database: `patients_db`

#### **Doctor Service** (Port 5002)
- Doctor profile management
- Availability scheduling
- Time slot generation
- Redis caching for availability queries
- PostgreSQL database: `doctors_db`

#### **Appointment Service** (Port 5003)
- Appointment booking with conflict detection
- Double-booking prevention using optimistic concurrency
- PostgreSQL xmin-based version control
- Event publishing (AppointmentBooked, AppointmentCancelled)
- PostgreSQL database: `appointments_db`

#### **Document Service** (Port 5004)
- Document upload/download
- MinIO S3-compatible object storage
- Metadata management
- Event publishing (DocumentUploaded)
- PostgreSQL database: `documents_db`

#### **API Gateway** (Port 5000)
- YARP reverse proxy for all microservices
- SignalR hub for real-time notifications
- Centralized routing

### AI Service (Python)

#### **Python AI Processor**
- **OCR**: Tesseract for text extraction from images
- **LangChain**: Structured data extraction using OpenAI GPT-3.5
- **RabbitMQ Consumer**: Listens for DocumentUploaded events
- **Prescription Parsing**: Extracts patient name, medications, diagnosis, doctor info
- **Confidence Scoring**: AI-powered quality assessment

### Infrastructure

- **Database:** PostgreSQL (4 separate databases)
- **Object Storage:** MinIO (S3-compatible)
- **Message Queue:** RabbitMQ (event-driven architecture)
- **Caching:** Redis (doctor availability caching)
- **Real-time:** SignalR (document processing notifications)
- **Orchestration:** Docker Compose

## 🚀 Getting Started

### Prerequisites

- Docker & Docker Compose
- .NET 9.0 SDK
- Python 3.13+
- Node.js 18+ (for frontend)

### Quick Start

1. **Start Infrastructure Services**

```bash
docker-compose up -d
```

This starts:
- PostgreSQL (port 5432)
- RabbitMQ (ports 5672, 15672)
- Redis (port 6379)
- MinIO (ports 9000, 9001)

2. **Run Database Migrations**

```bash
# Patient Service
cd backend/src/PatientService/API
dotnet ef database update

# Doctor Service
cd backend/src/DoctorService/API/DoctorService.API
dotnet ef database update

# Appointment Service
cd backend/src/AppointmentService/API/AppointmentService.API
dotnet ef database update

# Document Service
cd backend/src/DocumentService/API
dotnet ef database update
```

3. **Start Backend Services**

```bash
# Patient Service (Port 5001)
cd backend/src/PatientService/API
dotnet run

# Doctor Service (Port 5002)
cd backend/src/DoctorService/API/DoctorService.API
dotnet run

# Appointment Service (Port 5003)
cd backend/src/AppointmentService/API/AppointmentService.API
dotnet run

# Document Service (Port 5004)
cd backend/src/DocumentService/API
dotnet run

# API Gateway (Port 5000)
cd backend/src/APIGateway
dotnet run
```

4. **Start Python AI Service**

```bash
cd ai-service
pip install -r requirements.txt

# Create .env file with your OpenAI API key
echo "OPENAI_API_KEY=your_key_here" > .env

python -m app.main
```

5. **Access Services**

- **API Gateway**: http://localhost:5000
- **Patient Service**: http://localhost:5001/swagger
- **Doctor Service**: http://localhost:5002/swagger
- **Appointment Service**: http://localhost:5003/swagger
- **Document Service**: http://localhost:5004/swagger
- **RabbitMQ Management**: http://localhost:15672 (admin/admin123)
- **MinIO Console**: http://localhost:9001 (minioadmin/minioadmin)

### Frontend Setup

```bash
cd frontend
npm install
npm run dev
```

The application will be available at `http://localhost:5173`

## 📋 Features Implemented

### ✅ Patient Service
- Complete CRUD operations for patients
- Medical history tracking
- Medication management
- Allergy records
- Emergency contact information

### ✅ Doctor Service
- Doctor profile management
- Specialty-based search
- Availability scheduling (weekly recurring)
- Exception date handling (holidays, time off)
- Time slot generation (30-minute intervals)
- Redis caching for performance (15-minute TTL)

### ✅ Appointment Service
- Appointment booking with validation
- **Double-booking prevention** (overlapping time slot detection)
- **Optimistic concurrency control** (PostgreSQL xmin)
- Appointment status management (Scheduled, Completed, Cancelled, NoShow)
- Event-driven notifications via RabbitMQ

### ✅ Document Service
- Multipart file upload
- MinIO object storage integration
- Document metadata management
- Document types: Prescription, LabResult, MedicalReport, Insurance, Other
- Processing status tracking
- AI-extracted data storage

### ✅ API Gateway
- YARP reverse proxy routing all services
- SignalR hub for real-time updates
- Centralized access point

### ✅ Python AI Service
- **OCR Processing**: Tesseract text extraction from images
- **LangChain Integration**: Structured data extraction using GPT-3.5
- **Prescription Parsing**: Extracts:
  - Patient name
  - Doctor name
  - Medications (with dosage and frequency)
  - Diagnosis
  - Confidence score
- **Event-Driven**: RabbitMQ consumer for DocumentUploaded events
- **MinIO Integration**: Downloads documents for processing
- **Status Updates**: Updates document service via REST API

## 🛠️ Tech Stack

**Backend:**
- .NET 9.0
- Entity Framework Core 9.0
- PostgreSQL
- RabbitMQ (event bus)
- Redis (distributed caching)
- MinIO (object storage)
- YARP (reverse proxy)
- SignalR (real-time)

**AI/ML:**
- Python 3.13
- Tesseract OCR
- LangChain
- OpenAI GPT-3.5
- Pika (RabbitMQ client)
- Pillow (image processing)

**Frontend:**
- React 18
- TypeScript
- Tailwind CSS
- React Router
- React Dropzone

**Infrastructure:**
- Docker & Docker Compose
- PostgreSQL 16
- RabbitMQ 3
- Redis 7
- MinIO (latest)

## 📁 Project Structure

```
healthcare-appointment-platform/
├── backend/
│   └── src/
│       ├── PatientService/
│       │   ├── Domain/              # Domain entities
│       │   ├── Application/         # Business logic & DTOs
│       │   ├── Infrastructure/      # Data access & repositories
│       │   └── API/                 # REST controllers
│       ├── DoctorService/
│       ├── AppointmentService/
│       ├── DocumentService/
│       ├── APIGateway/
│       └── Shared/
│           ├── Common/              # Shared exceptions, interfaces
│           └── Messaging/           # RabbitMQ events & bus
├── ai-service/
│   └── app/
│       ├── main.py                  # RabbitMQ consumer & orchestrator
│       ├── ocr_processor.py         # Tesseract OCR
│       ├── prescription_extractor.py # LangChain + OpenAI
│       └── config.py                # Environment configuration
├── frontend/
│   └── src/
│       ├── components/
│       ├── pages/
│       └── types/
└── docker-compose.yml               # Infrastructure setup
```

## 🧪 Testing

### Test Endpoints

**Create a Patient:**
```bash
curl -X POST http://localhost:5000/api/patients \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "dateOfBirth": "1990-01-15T00:00:00Z",
    "email": "john.doe@example.com",
    "phone": "+1234567890",
    "address": "123 Main St",
    "emergencyContact": "Jane Doe",
    "emergencyContactPhone": "+1234567891"
  }'
```

**Create a Doctor:**
```bash
curl -X POST http://localhost:5000/api/doctors \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Sarah",
    "lastName": "Smith",
    "specialty": "Cardiology",
    "licenseNumber": "MD12345",
    "email": "dr.smith@hospital.com",
    "phone": "+1234567890",
    "yearsOfExperience": 15,
    "bio": "Experienced cardiologist"
  }'
```

**Book an Appointment:**
```bash
curl -X POST http://localhost:5000/api/appointments \
  -H "Content-Type: application/json" \
  -d '{
    "patientId": "patient-guid-here",
    "doctorId": "doctor-guid-here",
    "startTimeUtc": "2025-10-21T10:00:00Z",
    "endTimeUtc": "2025-10-21T10:30:00Z",
    "type": "InPerson",
    "reason": "Regular checkup"
  }'
```

**Upload a Document:**
```bash
curl -X POST http://localhost:5000/api/documents/upload \
  -F "file=@prescription.jpg" \
  -F "patientId=patient-guid-here" \
  -F "documentType=0"
```

## 🔑 Key Technical Highlights

### 1. **Clean Architecture**
Each service follows Clean Architecture with:
- Domain Layer (entities, interfaces)
- Application Layer (business logic, DTOs)
- Infrastructure Layer (data access, external services)
- API Layer (controllers, middleware)

### 2. **Double-Booking Prevention**
```csharp
var hasConflict = await _appointmentRepository.HasConflictingAppointmentAsync(
    doctorId, startTime, endTime, excludeAppointmentId, cancellationToken);

if (hasConflict)
    throw new ValidationException("TimeSlot", "The selected time slot is not available.");
```

### 3. **Optimistic Concurrency**
Using PostgreSQL's `xmin` system column for version control:
```csharp
entity.Property(e => e.Version)
    .HasColumnName("xmin")
    .HasColumnType("xid")
    .IsConcurrencyToken();
```

### 4. **Redis Caching**
Doctor availability slots cached for 15 minutes:
```csharp
var cacheKey = $"availability_slots_{doctorId}_{date:yyyy-MM-dd}";
await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(slots),
    new DistributedCacheEntryOptions {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
    });
```

### 5. **Event-Driven Architecture**
```csharp
await _eventBus.PublishAsync(new DocumentUploadedEvent
{
    DocumentId = document.Id,
    PatientId = document.PatientId,
    StoragePath = document.StoragePath
}, cancellationToken);
```

### 6. **AI-Powered Extraction**
LangChain with structured output parsing:
```python
prescription_data = self.prescription_extractor.extract_prescription_data(ocr_text)
# Returns: { patient_name, doctor_name, medications, diagnosis, confidence }
```

## 📊 Database Schema

### Patient Service
- `patients` - Patient profiles
- `medical_history` - Medical conditions
- `medications` - Current medications
- `allergies` - Allergy records

### Doctor Service
- `doctors` - Doctor profiles
- `doctor_availability` - Weekly schedules
- `availability_exceptions` - Special dates

### Appointment Service
- `appointments` - Booking records (with xmin versioning)

### Document Service
- `documents` - File metadata and AI extraction results

## 🔐 Environment Variables

### AI Service (.env)
```
OPENAI_API_KEY=your_openai_api_key
RABBITMQ_HOST=localhost
RABBITMQ_PORT=5672
RABBITMQ_USER=admin
RABBITMQ_PASS=admin123
MINIO_ENDPOINT=localhost:9000
MINIO_ACCESS_KEY=minioadmin
MINIO_SECRET_KEY=minioadmin
DOCUMENT_SERVICE_URL=http://localhost:5004
```

## 📝 License

This is a learning project built for educational purposes.

## 🙏 Acknowledgments

Built following:
- Microservices architecture patterns
- Clean Architecture principles
- Domain-Driven Design (DDD)
- Event-Driven Architecture (EDA)
- CQRS principles
- Healthcare compliance best practices

---

**Built with ❤️ using .NET 9.0, Python, and modern cloud-native technologies**
