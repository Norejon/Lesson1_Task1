// Код виведе лише ті гарячі сенсори, які на момент старту циклу foreach залишилися в списку (тобто були Online). 
// Сенсори, які мали температуру > 80, але статус Offline, будуть видалені методом RemoveAll і не потраплять у вивід.
// Автор очікував отримати моментальний знімок (snapshot) усіх гарячих сенсорів на момент виклику Where. 
// Проте через відкладене виконання (deferred execution) реальний запит виконується безпосередньо в циклі foreach — уже після того,
// як список був відфільтрований та модифікований.  

//Pastka z Select
var numbers = new List<int> { 1, 2, 3 };
int multiplier = 2;


var query = numbers.Select(n => n * multiplier);

multiplier = 10;

foreach (var val in query)
{
    Console.WriteLine(val);
}