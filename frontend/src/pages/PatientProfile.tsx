import { mockMedications, mockAppointments } from '../data/mockData';

const PatientProfile = () => {
  return (
    <div>
      <div className="mb-6">
        <h2 className="text-3xl font-bold text-gray-900 mb-2">My Profile</h2>
        <p className="text-gray-600">View and manage your medical information</p>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Personal Information */}
        <div className="lg:col-span-1">
          <div className="bg-white rounded-lg shadow p-6">
            <div className="flex flex-col items-center mb-6">
              <div className="w-24 h-24 bg-blue-500 rounded-full flex items-center justify-center text-white text-4xl mb-4">
                P
              </div>
              <h3 className="text-xl font-semibold text-gray-900">Patient User</h3>
              <p className="text-gray-500">ID: PT-001</p>
            </div>

            <div className="space-y-3 border-t pt-4">
              <div>
                <p className="text-sm text-gray-500">Email</p>
                <p className="font-medium text-gray-900">patient@example.com</p>
              </div>
              <div>
                <p className="text-sm text-gray-500">Phone</p>
                <p className="font-medium text-gray-900">(555) 123-4567</p>
              </div>
              <div>
                <p className="text-sm text-gray-500">Date of Birth</p>
                <p className="font-medium text-gray-900">January 15, 1985</p>
              </div>
              <div>
                <p className="text-sm text-gray-500">Blood Type</p>
                <p className="font-medium text-gray-900">O+</p>
              </div>
            </div>

            <button className="w-full mt-6 px-4 py-2 border-2 border-blue-600 text-blue-600 rounded-lg hover:bg-blue-50 transition-colors font-medium">
              Edit Profile
            </button>
          </div>
        </div>

        {/* Medical Information */}
        <div className="lg:col-span-2 space-y-6">
          {/* Current Medications */}
          <div className="bg-white rounded-lg shadow">
            <div className="px-6 py-4 border-b border-gray-200 flex justify-between items-center">
              <h3 className="text-xl font-semibold text-gray-900">Current Medications</h3>
              <button className="text-blue-600 hover:text-blue-700 font-medium">+ Add</button>
            </div>
            <div className="p-6">
              {mockMedications.length > 0 ? (
                <div className="space-y-4">
                  {mockMedications.map((medication) => (
                    <div key={medication.id} className="border border-gray-200 rounded-lg p-4">
                      <div className="flex justify-between items-start mb-2">
                        <h4 className="text-lg font-semibold text-gray-900">{medication.name}</h4>
                        <span className="px-3 py-1 bg-green-100 text-green-800 text-xs font-medium rounded-full">
                          Active
                        </span>
                      </div>
                      <div className="grid grid-cols-2 gap-4 text-sm">
                        <div>
                          <p className="text-gray-500">Dosage</p>
                          <p className="font-medium text-gray-900">{medication.dosage}</p>
                        </div>
                        <div>
                          <p className="text-gray-500">Frequency</p>
                          <p className="font-medium text-gray-900">{medication.frequency}</p>
                        </div>
                        <div>
                          <p className="text-gray-500">Prescribed By</p>
                          <p className="font-medium text-gray-900">{medication.prescribedBy}</p>
                        </div>
                        <div>
                          <p className="text-gray-500">Started</p>
                          <p className="font-medium text-gray-900">{medication.dateStarted}</p>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              ) : (
                <p className="text-gray-500">No current medications</p>
              )}
            </div>
          </div>

          {/* Allergies */}
          <div className="bg-white rounded-lg shadow">
            <div className="px-6 py-4 border-b border-gray-200 flex justify-between items-center">
              <h3 className="text-xl font-semibold text-gray-900">Allergies</h3>
              <button className="text-blue-600 hover:text-blue-700 font-medium">+ Add</button>
            </div>
            <div className="p-6">
              <div className="flex flex-wrap gap-2">
                <span className="px-4 py-2 bg-red-100 text-red-800 rounded-full text-sm font-medium">
                  Penicillin
                </span>
                <span className="px-4 py-2 bg-red-100 text-red-800 rounded-full text-sm font-medium">
                  Peanuts
                </span>
              </div>
            </div>
          </div>

          {/* Medical History */}
          <div className="bg-white rounded-lg shadow">
            <div className="px-6 py-4 border-b border-gray-200 flex justify-between items-center">
              <h3 className="text-xl font-semibold text-gray-900">Medical History</h3>
              <button className="text-blue-600 hover:text-blue-700 font-medium">+ Add</button>
            </div>
            <div className="p-6">
              <div className="space-y-3">
                <div className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                  <div>
                    <p className="font-medium text-gray-900">Type 2 Diabetes</p>
                    <p className="text-sm text-gray-600">Diagnosed: June 2020</p>
                  </div>
                </div>
                <div className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                  <div>
                    <p className="font-medium text-gray-900">Hypertension</p>
                    <p className="text-sm text-gray-600">Diagnosed: June 2020</p>
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Appointment History */}
          <div className="bg-white rounded-lg shadow">
            <div className="px-6 py-4 border-b border-gray-200">
              <h3 className="text-xl font-semibold text-gray-900">Recent Appointments</h3>
            </div>
            <div className="p-6">
              <div className="space-y-3">
                {mockAppointments.slice(0, 3).map((appointment) => (
                  <div key={appointment.id} className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                    <div>
                      <p className="font-medium text-gray-900">{appointment.doctorName}</p>
                      <p className="text-sm text-gray-600">{appointment.type}</p>
                    </div>
                    <div className="text-right">
                      <p className="text-sm font-medium text-gray-900">{appointment.date}</p>
                      <span className={`text-xs px-2 py-1 rounded-full ${
                        appointment.status === 'completed'
                          ? 'bg-gray-200 text-gray-700'
                          : 'bg-blue-100 text-blue-700'
                      }`}>
                        {appointment.status}
                      </span>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default PatientProfile;
