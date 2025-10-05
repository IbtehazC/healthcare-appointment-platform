# Healthcare Appointment Platform

A comprehensive healthcare platform with AI-powered document processing capabilities.

## 🎯 Project Overview

This platform enables patients to:
- Book appointments with healthcare professionals
- Browse and search for doctors by specialty
- Upload medical documents (prescriptions, lab results)
- Manage their medical profile and medications
- Get AI-powered data extraction from document uploads

## 🏗️ Architecture

### Frontend (React + TypeScript)
- **Framework:** Vite + React 18 + TypeScript
- **Styling:** Tailwind CSS
- **Routing:** React Router v6
- **File Upload:** React Dropzone

### Backend Services (Coming Soon)
- **Patient Service:** .NET Core - Patient management
- **Doctor Service:** .NET Core - Doctor profiles and availability
- **Appointment Service:** .NET Core - Booking and scheduling
- **Document Service:** .NET Core - File storage and metadata
- **AI Processor:** Python FastAPI - OCR and data extraction

### Infrastructure (Coming Soon)
- **Database:** PostgreSQL
- **Blob Storage:** MinIO (S3-compatible)
- **Message Queue:** RabbitMQ
- **Real-time:** SignalR

## 🚀 Getting Started

### Frontend Setup

```bash
cd frontend
npm install
npm run dev
```

The application will be available at `http://localhost:5173`

## 📋 Features

### Day 0 (Completed)
- ✅ Professional healthcare dashboard
- ✅ Doctor listing and search
- ✅ Appointment booking interface
- ✅ Document upload with drag-and-drop
- ✅ Patient profile management
- ✅ Responsive design with Tailwind CSS

### Coming Next (Week 1)
- Patient Service (.NET Core)
- Doctor Service (.NET Core)
- Appointment Service with conflict detection
- Document Service with MinIO integration
- API Gateway with YARP

### Week 2
- Python AI Service (Tesseract OCR + LangChain)
- Real-time processing updates (SignalR)
- End-to-end document processing flow
- Testing and deployment

## 🛠️ Tech Stack

**Frontend:**
- React 18
- TypeScript
- Tailwind CSS
- React Router
- React Dropzone

**Backend (Planned):**
- .NET 8
- PostgreSQL
- MinIO
- RabbitMQ
- Python (FastAPI)
- Tesseract OCR
- LangChain + OpenAI GPT-4

## 📁 Project Structure

```
healthcare-appointment-platform/
├── frontend/                 # React frontend application
│   ├── src/
│   │   ├── components/      # Reusable components
│   │   ├── pages/           # Page components
│   │   ├── types/           # TypeScript type definitions
│   │   ├── data/            # Mock data
│   │   └── App.tsx          # Main app component
│   └── package.json
├── services/                # Backend services (coming soon)
│   ├── PatientService/
│   ├── DoctorService/
│   ├── AppointmentService/
│   └── DocumentService/
└── ai-processor/            # Python AI service (coming soon)
```

## 🎨 Pages

1. **Dashboard** (`/`) - Overview of appointments and quick actions
2. **Doctors** (`/doctors`) - Browse and search healthcare professionals
3. **Book Appointment** (`/book`) - Schedule appointments with doctors
4. **Upload Document** (`/upload`) - Upload and process medical documents
5. **My Profile** (`/profile`) - View and manage medical information

## 📝 License

This is a learning project built for educational purposes.

## 🙏 Acknowledgments

Built following microservices architecture patterns and healthcare compliance best practices.
