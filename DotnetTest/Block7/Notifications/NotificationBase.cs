namespace Block7.Notifications
{
    public abstract class NotificationBase
    {
        public abstract void Send(string message);

        protected string FormatMessage(string message) => $"[Booking] {message}";
    }

    public interface INotificationChannel
    {
        void Send(string message);
    }
}

//Чому доцільно мати і абстрактний клас, і інтерфейс?
// Абстрактний клас NotificationBase потрібен для перевикористання коду, адже він містить уже готову спільну логіку
// форматування повідомлень (FormatMessage), яку не доведеться дублювати в кожному класі. 
// Водночас інтерфейс INotificationChannel створює гнучкий контракт, 
// який дозволяє іншим частинам програми працювати з будь-яким каналом сповіщень, не прив'язуючись до конкретної ієрархії класів.

//Що б змінилося, якби EmailNotification мав успадкувати інший клас?
// Оскільки в C# заборонене множинне успадкування (клас може мати лише одного батька), 
// EmailNotification не зміг би одночасно успадкувати і NotificationBase, і якийсь інший сторонній клас. 
// У такому разі інтерфейс INotificationChannel врятував би ситуацію: наш клас успадкував би сторонній клас, 
// але продовжив би реалізовувати інтерфейс сповіщень, хоч логіку форматування тексту довелося б писати заново або виносити в окремий сервіс.