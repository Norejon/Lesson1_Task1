public interface INotificationChannel
{
    void Send(string message);
}

// Канали доставки
public class EmailChannel : INotificationChannel
{
    public void Send(string message) => Console.WriteLine($"Email: {message}");
}

public class SmsChannel : INotificationChannel
{
    public void Send(string message) => Console.WriteLine($"SMS: {message}");
}

// Легко додаємо новий канал без модифікації старого коду!
public class SlackChannel : INotificationChannel
{
    public void Send(string message) => Console.WriteLine($"Slack: {message}");
}

// Універсальний Notifier, що використовує композицію
public class CompositeNotifier
{
    private readonly IEnumerable<INotificationChannel> _channels;

    public CompositeNotifier(IEnumerable<INotificationChannel> channels)
    {
        _channels = channels;
    }

    public void Notify(string message)
    {
        foreach (var channel in _channels)
        {
            channel.Send(message);
        }
    }
}

//Чому ця ієрархія - приклад вибухового зростання підкласів?  
//Тому що ми намагаємося реалізувати комбінацію незалежних функціональностей (Email, SMS, пріоритет терміновості) через успадкування. 
//Якщо завтра додасться канал Slack та канал Telegram, кількість комбінацій (класів) почне зростати 
// експоненціально: SmsSlackNotifier, EmailSlackTelegramNotifier, UrgentSmsSlackNotifier і так далі. Це веде до величезного дублювання коду.  