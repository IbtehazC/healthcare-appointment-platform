using Microsoft.AspNetCore.SignalR;

namespace APIGateway.Hubs;

public class NotificationHub : Hub
{
    public async Task SendNotificationToUser(string userId, string message)
    {
        await Clients.User(userId).SendAsync("ReceiveNotification", message);
    }

    public async Task SendDocumentProcessingUpdate(string userId, string documentId, string status, string? extractedData)
    {
        await Clients.User(userId).SendAsync("DocumentProcessingUpdate", new
        {
            documentId,
            status,
            extractedData,
            timestamp = DateTime.UtcNow
        });
    }

    public async Task SendAppointmentNotification(string userId, string appointmentId, string eventType)
    {
        await Clients.User(userId).SendAsync("AppointmentNotification", new
        {
            appointmentId,
            eventType,
            timestamp = DateTime.UtcNow
        });
    }
}
