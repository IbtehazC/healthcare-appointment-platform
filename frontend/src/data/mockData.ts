import type { Doctor, Appointment, Medication } from '../types/index';

export const mockDoctors: Doctor[] = [
  {
    id: '1',
    name: 'Dr. Sarah Chen',
    specialty: 'Cardiologist',
    imageUrl: 'https://i.pravatar.cc/150?img=1',
    bio: 'Board-certified cardiologist with 15 years of experience in preventive cardiology and heart disease management.',
    availability: []
  },
  {
    id: '2',
    name: 'Dr. Michael Rodriguez',
    specialty: 'General Practitioner',
    imageUrl: 'https://i.pravatar.cc/150?img=12',
    bio: 'Experienced family physician focused on comprehensive primary care and preventive medicine.',
    availability: []
  },
  {
    id: '3',
    name: 'Dr. Emily Thompson',
    specialty: 'Dermatologist',
    imageUrl: 'https://i.pravatar.cc/150?img=5',
    bio: 'Specialist in medical and cosmetic dermatology with expertise in skin cancer screening.',
    availability: []
  },
  {
    id: '4',
    name: 'Dr. James Wilson',
    specialty: 'Orthopedic Surgeon',
    imageUrl: 'https://i.pravatar.cc/150?img=13',
    bio: 'Orthopedic surgeon specializing in sports injuries and joint replacement procedures.',
    availability: []
  },
  {
    id: '5',
    name: 'Dr. Lisa Martinez',
    specialty: 'Pediatrician',
    imageUrl: 'https://i.pravatar.cc/150?img=9',
    bio: 'Pediatrician dedicated to providing compassionate care for children from infancy through adolescence.',
    availability: []
  }
];

export const mockAppointments: Appointment[] = [
  {
    id: '1',
    doctorId: '1',
    doctorName: 'Dr. Sarah Chen',
    date: '2025-10-08',
    time: '10:00 AM',
    type: 'Annual Checkup',
    status: 'upcoming'
  },
  {
    id: '2',
    doctorId: '2',
    doctorName: 'Dr. Michael Rodriguez',
    date: '2025-10-12',
    time: '2:30 PM',
    type: 'Follow-up',
    status: 'upcoming'
  },
  {
    id: '3',
    doctorId: '3',
    doctorName: 'Dr. Emily Thompson',
    date: '2025-09-28',
    time: '11:00 AM',
    type: 'Skin Screening',
    status: 'completed'
  }
];

export const mockMedications: Medication[] = [
  {
    id: '1',
    name: 'Metformin',
    dosage: '1000mg',
    frequency: 'Twice daily',
    prescribedBy: 'Dr. Sarah Chen',
    dateStarted: '2025-06-15'
  },
  {
    id: '2',
    name: 'Lisinopril',
    dosage: '10mg',
    frequency: 'Once daily',
    prescribedBy: 'Dr. Sarah Chen',
    dateStarted: '2025-06-15'
  }
];
