using System;

namespace Block7.Notifications
{
    public class SmsNotification : NotificationBase, INotificationChannel
    {
        public override void Send(string message)
        {
            string finalMessage = FormatMessage(message);
            Console.WriteLine($"SMS sent: {finalMessage}");
        }
    }
}