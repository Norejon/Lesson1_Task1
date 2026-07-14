namespace Block7.Notifications
{
    public class EmailNotification : NotificationBase, INotificationChannel
    {
        public override void Send(string message)
        {
            string finalMessage = FormatMessage(message);
            Console.WriteLine($"Email sent: {finalMessage}");
        }
    }
}