# Backend Services Implementation Guide

## Current Progress

### ✅ Completed
1. **Infrastructure Setup**
   - Docker Compose with PostgreSQL, MinIO, RabbitMQ, Redis
   - Environment configuration (.env.example)
   - Database initialization scripts

2. **Shared Projects**
   - `Shared.Common`: Base entities, Result pattern, Repository interfaces, Custom exceptions
   - `Shared.Messaging`: RabbitMQ event bus, Integration events, Configuration

3. **Patient Service - In Progress**
   - ✅ Project structure created (Domain, Application, Infrastructure, API)
   - ✅ Domain entities: Patient, Medication, MedicalHistory
   - ✅ Repository interfaces
   - ✅ DTOs created
   - ⏳ Services layer (next step)
   - ⏳ Infrastructure implementation
   - ⏳ API controllers

## Next Steps for Patient Service

### 1. Application Layer Services

Create `PatientService.Application/Services/PatientAppService.cs`:
```csharp
using PatientService.Application.DTOs;
using PatientService.Domain.Interfaces;
using Shared.Common.Models;

public class PatientAppService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IMedicationRepository _medicationRepository;

    // Implement:
    // - GetPatientAsync(Guid id)
    // - CreatePatientAsync(CreatePatientDto dto)
    // - UpdatePatientAsync(Guid id, UpdatePatientDto dto)
    // - GetMedicationsAsync(Guid patientId)
    // - AddMedicationAsync(Guid patientId, CreateMedicationDto dto)
}
```

### 2. Infrastructure Layer

**PatientDbContext.cs**:
```csharp
public class PatientDbContext : DbContext
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<MedicalHistory> MedicalHistories => Set<MedicalHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure relationships
        // Add indexes on email, patientId
        // Set required fields
    }
}
```

**Repository Implementations**:
- `PatientRepository.cs`
- `MedicationRepository.cs`

### 3. API Layer

**PatientsController.cs**:
```csharp
[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreatePatient([FromBody] CreatePatientDto dto);

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPatient(Guid id);

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdatePatient(Guid id, [FromBody] UpdatePatientDto dto);

    [HttpGet("{id}/medications")]
    public async Task<IActionResult> GetMedications(Guid id);

    [HttpPost("{id}/medications")]
    public async Task<IActionResult> AddMedication(Guid id, [FromBody] CreateMedicationDto dto);
}
```

**Program.cs Configuration**:
```csharp
builder.Services.AddDbContext<PatientDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PatientsDb")));

builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IMedicationRepository, MedicationRepository>();
builder.Services.AddScoped<PatientAppService>();

// Add Swagger, CORS, etc.
```

### 4. Create Migration

```bash
cd backend/src/PatientService/API
dotnet ef migrations add InitialCreate --project ../Infrastructure
dotnet ef database update --project ../Infrastructure
```

### 5. Test with Swagger

Start infrastructure:
```bash
cd healthcare-appointment-platform
docker-compose up -d
```

Run Patient Service:
```bash
cd backend/src/PatientService/API
dotnet run
```

Access Swagger: `http://localhost:5001/swagger`

## Remaining Services

### Doctor Service (Similar Structure)

**Entities**:
- Doctor (Id, Name, Specialty, Bio, Email, Phone)
- DoctorAvailability (DoctorId, DayOfWeek, StartTime, EndTime, SlotDurationMinutes)
- AvailabilityException (DoctorId, Date, IsAvailable, CustomStartTime, CustomEndTime)

**Key Features**:
- Availability slot calculation algorithm
- Redis caching for calculated slots
- Specialty filtering

**Endpoints**:
- `GET /api/doctors` - List doctors with filters
- `GET /api/doctors/{id}` - Doctor profile
- `GET /api/doctors/{id}/availability?date={date}` - Get available time slots
- `POST /api/doctors/{id}/availability` - Set recurring schedule
- `POST /api/doctors/{id}/exceptions` - Add day off or custom hours

### Appointment Service

**Entities**:
- Appointment (Id, PatientId, DoctorId, StartTimeUtc, EndTimeUtc, Status, ReasonForVisit, Notes)
- Use `[Timestamp]` attribute for optimistic concurrency

**Key Features**:
- Double-booking prevention with optimistic concurrency
- Conflict detection algorithm
- Event publishing (AppointmentBooked, AppointmentCancelled)

**Booking Algorithm**:
1. Validate time is in future
2. Check doctor availability (call Doctor Service or shared DB)
3. Check for overlapping appointments (SQL query with transaction)
4. Create appointment with version check
5. Publish event to RabbitMQ
6. Handle `DbUpdateConcurrencyException` → return 409 Conflict

**Endpoints**:
- `POST /api/appointments` - Book appointment
- `GET /api/appointments/patient/{id}` - Patient's appointments
- `GET /api/appointments/doctor/{id}` - Doctor's schedule
- `PATCH /api/appointments/{id}/cancel` - Cancel appointment

### Document Service

**Dependencies**:
```bash
dotnet add package Minio
```

**Entities**:
- Document (Id, PatientId, FileName, StoragePath, FileSize, DocumentType, Status, ExtractedData)

**MinIO Integration**:
```csharp
var minioClient = new MinioClient()
    .WithEndpoint("localhost:9000")
    .WithCredentials("minioadmin", "minioadmin123")
    .Build();

await minioClient.PutObjectAsync(new PutObjectArgs()
    .WithBucket("medical-documents")
    .WithObject(fileName)
    .WithStreamData(fileStream)
    .WithObjectSize(fileSize));
```

**Event Flow**:
1. Upload file → Save to MinIO
2. Save metadata to PostgreSQL
3. Publish `DocumentUploadedEvent` to RabbitMQ
4. AI Service processes
5. Receive `DocumentProcessingCompleteEvent`
6. Update document status and save extracted data

**Endpoints**:
- `POST /api/documents/upload` - Upload file (multipart/form-data)
- `GET /api/documents/{id}` - Get metadata
- `GET /api/documents/{id}/download` - Download file
- `GET /api/documents/patient/{patientId}` - List documents
- `PATCH /api/documents/{id}` - Update after processing

### API Gateway

**Install YARP**:
```bash
dotnet add package Yarp.ReverseProxy
dotnet add package Microsoft.AspNetCore.SignalR
```

**appsettings.json**:
```json
{
  "ReverseProxy": {
    "Routes": {
      "patients-route": {
        "ClusterId": "patient-service",
        "Match": { "Path": "/api/patients/{**catch-all}" }
      },
      "doctors-route": {
        "ClusterId": "doctor-service",
        "Match": { "Path": "/api/doctors/{**catch-all}" }
      },
      "appointments-route": {
        "ClusterId": "appointment-service",
        "Match": { "Path": "/api/appointments/{**catch-all}" }
      },
      "documents-route": {
        "ClusterId": "document-service",
        "Match": { "Path": "/api/documents/{**catch-all}" }
      }
    },
    "Clusters": {
      "patient-service": {
        "Destinations": {
          "destination1": { "Address": "http://localhost:5001" }
        }
      },
      "doctor-service": {
        "Destinations": {
          "destination1": { "Address": "http://localhost:5002" }
        }
      },
      "appointment-service": {
        "Destinations": {
          "destination1": { "Address": "http://localhost:5003" }
        }
      },
      "document-service": {
        "Destinations": {
          "destination1": { "Address": "http://localhost:5004" }
        }
      }
    }
  }
}
```

**SignalR Hub**:
```csharp
public class DocumentProcessingHub : Hub
{
    public async Task SubscribeToDocument(Guid documentId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, documentId.ToString());
    }

    // Called by RabbitMQ consumer when processing updates arrive
    public async Task NotifyProcessingUpdate(Guid documentId, string status, object data)
    {
        await Clients.Group(documentId.ToString()).SendAsync("ProcessingUpdate", status, data);
    }
}
```

### Python AI Service

**Project Structure**:
```
ai-processor/
├── app/
│   ├── main.py
│   ├── config.py
│   ├── ocr/
│   │   ├── preprocessor.py
│   │   └── extractor.py
│   ├── extraction/
│   │   ├── prescription_extractor.py
│   │   └── models.py
│   ├── consumers/
│   │   └── document_consumer.py
│   └── utils/
│       └── minio_client.py
├── requirements.txt
└── Dockerfile
```

**requirements.txt**:
```
fastapi==0.115.0
uvicorn[standard]==0.32.1
pika==1.3.2
pytesseract==0.3.13
opencv-python==4.10.0.84
pillow==11.0.0
langchain==0.3.13
langchain-openai==0.2.14
pydantic==2.10.4
minio==7.2.11
python-multipart==0.0.20
httpx==0.28.1
```

**OCR Pipeline** (`ocr/extractor.py`):
```python
class OCRExtractor:
    def preprocess_image(self, image_path):
        # 1. Read image
        # 2. Convert to grayscale
        # 3. Resize if needed
        # 4. Denoise
        # 5. Adaptive thresholding
        # 6. Deskew
        return processed_image

    def extract_text(self, image_path):
        processed = self.preprocess_image(image_path)
        text = pytesseract.image_to_string(processed, config='--psm 6')
        confidence = self.calculate_confidence(processed)
        return {'text': text, 'confidence': confidence}
```

**LangChain Extraction** (`extraction/prescription_extractor.py`):
```python
from langchain_openai import ChatOpenAI
from langchain.chains import create_extraction_chain_pydantic

class PrescriptionExtractor:
    def __init__(self):
        self.llm = ChatOpenAI(model="gpt-4", temperature=0)

    def extract(self, ocr_text):
        # Use Pydantic model for structured output
        # Extract medications, dosages, frequencies
        # Calculate confidence score
        return extracted_data
```

**RabbitMQ Consumer** (`consumers/document_consumer.py`):
```python
def callback(ch, method, properties, body):
    event = json.loads(body)
    document_id = event['documentId']

    # 1. Download from MinIO
    file_path = download_from_minio(event['fileName'])

    # 2. OCR
    ocr_result = ocr_extractor.extract_text(file_path)

    # 3. LangChain extraction
    structured_data = prescription_extractor.extract(ocr_result['text'])

    # 4. Publish completion event
    publish_event('documentprocessingcomplete', {
        'documentId': document_id,
        'success': True,
        'extractedData': structured_data,
        'confidenceScore': structured_data['confidence']
    })
```

## Testing Strategy

### 1. Unit Tests
- Domain entity validation
- Service logic
- Repository queries

### 2. Integration Tests
- Database operations
- API endpoints
- Event publishing/consuming

### 3. End-to-End Test Flow
1. Create patient via API
2. Upload prescription image
3. Verify document saved to MinIO
4. Verify event published to RabbitMQ
5. AI service processes document
6. Verify extracted data saved
7. Verify SignalR notification sent
8. Frontend displays extracted medications
9. User confirms and saves to profile
10. Verify medications saved to patient record

### 4. Test Sample Prescription Images
Prepare test images:
- Clear printed prescription
- Handwritten prescription
- Blurry photo
- Multiple medications
- Complex dosage instructions

## Deployment

### Docker Compose for All Services

Add to docker-compose.yml:
```yaml
  patient-service:
    build: ./backend/src/PatientService/API
    ports:
      - "5001:8080"
    environment:
      - ConnectionStrings__DefaultConnection=Host=postgres;Database=patients_db;Username=healthadmin;Password=health123
    depends_on:
      - postgres

  # Similar for doctor-service, appointment-service, document-service

  api-gateway:
    build: ./backend/src/ApiGateway
    ports:
      - "5000:8080"
    depends_on:
      - patient-service
      - doctor-service
      - appointment-service
      - document-service

  ai-processor:
    build: ./ai-processor
    environment:
      - OPENAI_API_KEY=${OPENAI_API_KEY}
    depends_on:
      - rabbitmq
      - minio
```

## Performance Considerations

1. **Caching**: Redis for doctor availability slots (15-min TTL)
2. **Pagination**: All list endpoints should support pagination
3. **Indexes**: Add indexes on foreign keys, email, date fields
4. **Connection Pooling**: Configure EF Core and Npgsql connection pooling
5. **File Upload**: Stream large files, don't buffer in memory

## Security Considerations (Future)

1. Add JWT authentication
2. Encrypt sensitive patient data at rest
3. Add audit logging for PHI access
4. Implement rate limiting
5. Add input validation and sanitization
6. Configure CORS properly

## Monitoring (Future)

1. Add Serilog for structured logging
2. Add health check endpoints
3. Add Prometheus metrics
4. Configure distributed tracing (OpenTelemetry)
