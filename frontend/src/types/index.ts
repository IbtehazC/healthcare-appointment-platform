export interface Doctor {
  id: string;
  name: string;
  specialty: string;
  imageUrl?: string;
  bio: string;
  availability: TimeSlot[];
}

export interface TimeSlot {
  date: string;
  time: string;
  available: boolean;
}

export interface Appointment {
  id: string;
  doctorId: string;
  doctorName: string;
  date: string;
  time: string;
  type: string;
  status: 'upcoming' | 'completed' | 'cancelled';
}

export interface Medication {
  id: string;
  name: string;
  dosage: string;
  frequency: string;
  prescribedBy: string;
  dateStarted: string;
}

export interface UploadedDocument {
  id: string;
  fileName: string;
  fileSize: number;
  uploadDate: Date;
  type: 'prescription' | 'lab_result' | 'insurance_card';
  status: 'processing' | 'completed' | 'failed';
  extractedData?: any;
}
