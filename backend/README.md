# Healthcare Platform - Backend Services

## Architecture

This backend follows a microservices architecture with the following services:

### Services
1. **Patient Service** (Port 5001) - Patient management, medical history, medications
2. **Doctor Service** (Port 5002) - Doctor profiles, specialties, availability
3. **Appointment Service** (Port 5003) - Booking, scheduling, conflict detection
4. **Document Service** (Port 5004) - File upload, storage, metadata
5. **API Gateway** (Port 5000) - YARP reverse proxy + SignalR for real-time updates
6. **AI Processor** (Port 8000) - Python FastAPI with OCR + LangChain

### Infrastructure
- **PostgreSQL** - 4 separate databases (one per service)
- **MinIO** - S3-compatible object storage for documents
- **RabbitMQ** - Message queue for async processing
- **Redis** - Caching for doctor availability slots

## Prerequisites

- .NET 8 SDK
- Python 3.11+
- Docker & Docker Compose
- Node.js (for frontend)

## Getting Started

### 1. Start Infrastructure

```bash
# From the healthcare-appointment-platform directory
docker-compose up -d

# Verify all services are running
docker-compose ps
```

Access management UIs:
- RabbitMQ Management: http://localhost:15672 (admin/admin123)
- MinIO Console: http://localhost:9001 (minioadmin/minioadmin123)

### 2. Configure Environment

```bash
cp .env.example .env
# Edit .env and add your OpenAI API key
```

### 3. Run Backend Services

```bash
cd backend/src

# Run each service in a separate terminal or use dotnet run
cd PatientService && dotnet run
cd DoctorService && dotnet run
cd AppointmentService && dotnet run
cd DocumentService && dotnet run
cd ApiGateway && dotnet run
```

### 4. Run AI Service

```bash
cd ai-processor
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8000
```

### 5. Run Frontend

```bash
cd frontend
npm install
npm run dev
```

## Database Migrations

Each service manages its own database with EF Core migrations.

```bash
# Example: Patient Service
cd backend/src/PatientService
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Project Structure

```
backend/
├── src/
│   ├── Shared/
│   │   ├── Common/              # Shared models, utilities
│   │   └── Messaging/           # RabbitMQ abstractions
│   ├── PatientService/
│   │   ├── Domain/              # Entities, interfaces
│   │   ├── Application/         # DTOs, services
│   │   ├── Infrastructure/      # EF Core, repositories
│   │   └── API/                 # Controllers, startup
│   ├── DoctorService/
│   ├── AppointmentService/
│   ├── DocumentService/
│   └── ApiGateway/
└── scripts/
    └── init-databases.sh

ai-processor/
├── app/
│   ├── main.py
│   ├── ocr/                     # Tesseract OCR
│   ├── extraction/              # LangChain + GPT-4
│   ├── consumers/               # RabbitMQ consumer
│   └── utils/
└── requirements.txt
```

## API Endpoints

All requests go through API Gateway (http://localhost:5000)

### Patient Service
- `POST /api/patients` - Register patient
- `GET /api/patients/{id}` - Get patient profile
- `GET /api/patients/{id}/medications` - List medications
- `POST /api/patients/{id}/medications` - Add medication

### Doctor Service
- `GET /api/doctors` - List doctors
- `GET /api/doctors/{id}` - Get doctor profile
- `GET /api/doctors/{id}/availability?date={date}` - Get available slots

### Appointment Service
- `POST /api/appointments` - Book appointment
- `GET /api/appointments/patient/{id}` - Patient's appointments
- `PATCH /api/appointments/{id}/cancel` - Cancel appointment

### Document Service
- `POST /api/documents/upload` - Upload document
- `GET /api/documents/{id}` - Get document metadata
- `GET /api/documents/{id}/download` - Download file

## Event-Driven Architecture

### RabbitMQ Events

**Document Upload Flow:**
1. Document Service → `DocumentUploaded` event
2. AI Service consumes event
3. Processes OCR + extraction
4. AI Service → `ProcessingComplete` event
5. API Gateway broadcasts via SignalR to frontend

**Appointment Booking Flow:**
1. Appointment Service → `AppointmentRequested` event
2. Doctor Service validates availability
3. Doctor Service → `AppointmentConfirmed/Rejected` event

## Development Tips

### Clean Architecture
Each .NET service follows Clean Architecture:
- **Domain**: Business entities and interfaces (no dependencies)
- **Application**: DTOs, services, business logic
- **Infrastructure**: EF Core, external services, implementations
- **API**: Controllers, middleware, startup configuration

### Testing
```bash
# Run unit tests
dotnet test

# Run integration tests
dotnet test --filter Category=Integration
```

### Debugging
- Use Visual Studio or VS Code with launch.json configurations
- Each service has Swagger UI at `http://localhost:{port}/swagger`

## Troubleshooting

**Database connection issues:**
```bash
# Check if PostgreSQL is running
docker-compose ps postgres

# View logs
docker-compose logs postgres
```

**RabbitMQ messages not processing:**
```bash
# Check queue status in management UI
# http://localhost:15672/#/queues

# View service logs
docker-compose logs rabbitmq
```

**MinIO upload failures:**
```bash
# Verify bucket exists in MinIO console
# http://localhost:9001

# Check MinIO logs
docker-compose logs minio
```

## Production Considerations

- Add JWT authentication
- Implement rate limiting
- Add comprehensive logging (Serilog)
- Set up health checks
- Configure HTTPS/SSL
- Add API versioning
- Implement circuit breakers
- Set up monitoring (Prometheus/Grafana)
- Configure backup strategies for databases
