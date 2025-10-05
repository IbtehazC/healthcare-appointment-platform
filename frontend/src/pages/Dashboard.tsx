import { mockAppointments } from '../data/mockData';
import { Link } from 'react-router-dom';

const Dashboard = () => {
  const upcomingAppointments = mockAppointments.filter(a => a.status === 'upcoming');

  return (
    <div>
      <h2 className="text-3xl font-bold text-gray-900 mb-6">Welcome to Your Healthcare Dashboard</h2>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
        {/* Quick Stats */}
        <div className="bg-white p-6 rounded-lg shadow">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-gray-500 text-sm">Upcoming Appointments</p>
              <p className="text-3xl font-bold text-blue-600">{upcomingAppointments.length}</p>
            </div>
            <div className="text-4xl">📅</div>
          </div>
        </div>

        <div className="bg-white p-6 rounded-lg shadow">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-gray-500 text-sm">Active Medications</p>
              <p className="text-3xl font-bold text-green-600">2</p>
            </div>
            <div className="text-4xl">💊</div>
          </div>
        </div>

        <div className="bg-white p-6 rounded-lg shadow">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-gray-500 text-sm">Documents</p>
              <p className="text-3xl font-bold text-purple-600">0</p>
            </div>
            <div className="text-4xl">📄</div>
          </div>
        </div>
      </div>

      {/* Upcoming Appointments */}
      <div className="bg-white rounded-lg shadow mb-8">
        <div className="px-6 py-4 border-b border-gray-200">
          <h3 className="text-xl font-semibold text-gray-900">Upcoming Appointments</h3>
        </div>
        <div className="p-6">
          {upcomingAppointments.length > 0 ? (
            <div className="space-y-4">
              {upcomingAppointments.map((appointment) => (
                <div key={appointment.id} className="flex items-center justify-between p-4 bg-blue-50 rounded-lg">
                  <div>
                    <p className="font-semibold text-gray-900">{appointment.doctorName}</p>
                    <p className="text-sm text-gray-600">{appointment.type}</p>
                  </div>
                  <div className="text-right">
                    <p className="font-medium text-gray-900">{appointment.date}</p>
                    <p className="text-sm text-gray-600">{appointment.time}</p>
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <p className="text-gray-500">No upcoming appointments</p>
          )}
        </div>
      </div>

      {/* Quick Actions */}
      <div className="bg-white rounded-lg shadow">
        <div className="px-6 py-4 border-b border-gray-200">
          <h3 className="text-xl font-semibold text-gray-900">Quick Actions</h3>
        </div>
        <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-4">
          <Link
            to="/book"
            className="flex items-center p-4 border-2 border-blue-200 rounded-lg hover:bg-blue-50 transition-colors"
          >
            <span className="text-3xl mr-4">📅</span>
            <div>
              <p className="font-semibold text-gray-900">Book Appointment</p>
              <p className="text-sm text-gray-600">Schedule a visit with a doctor</p>
            </div>
          </Link>

          <Link
            to="/upload"
            className="flex items-center p-4 border-2 border-green-200 rounded-lg hover:bg-green-50 transition-colors"
          >
            <span className="text-3xl mr-4">📄</span>
            <div>
              <p className="font-semibold text-gray-900">Upload Document</p>
              <p className="text-sm text-gray-600">Upload prescription or lab results</p>
            </div>
          </Link>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
