//1
// int a = 1;
// string b ="bebe";
// bool c =true;
// double d = 2.2;

// Console.WriteLine(a +b+c+d);

//2
// string e = Console.ReadLine()!;
// int f = int.Parse(e);
// if (f % 2 == 0)
// {
//     Console.WriteLine("Parne");
// }
// else
// {
//     Console.WriteLine("Neparne");
// }
// Console.WriteLine(e);

// for(int i = 0; i <= f; i++)
// {
//     Console.WriteLine(i);
// }

// int g =0;
// while (g >= f)
// {
//     Console.WriteLine(g);
//     g++;
// }

//3
// class Program
// {
//     static int Add(int a, int b)
//     {
//         return a+b;
//     }
//     static string Greet(string name)
//     {
//         return $"Привіт {name}";
//     }

//     static void Main(string[] args)
//     {
//         int sum = Add(3,5);
//         Console.WriteLine(sum);
//         string greating = Greet("Noob");
//     }
// }

//4
// int[] k= [1,4,2,6,4,3];
// int max = k[0];
// for(int i =0; i < k.Length; i++)
// {
//     if (k[i] > max)
//     {
//         max= k[i];
//     }
// }
// Console.WriteLine(max);


// List<string> names = ["Lina","Nastya", "Andriy"];
// foreach (string n in names)
// {
//     Console.WriteLine(n);
// }

//lesson 2 - task 1
// Person person1 = new Person("Nazar", 25);
// Person person2 = new Person("Anna", 23);
// Person person3 = new Person("George", 32);


// person2.Introduce();
// person3.Introduce();
// class Person
// {
//     public string Name { get; init; }

//     private int _age;

//     public int Age
//     {
//         get { return _age; }
//         set 
//         { 
//             if (value < 0)
//             {
//                 throw new ArgumentException("Вік не може бути від'ємним!"); 
//             }
//             _age = value; 
//         }
//     }

//     public Person(string name, int age)
//     {
//         Name = name;
//         Age = age; 
//     }

//     public void Introduce()
//     {
//         Console.WriteLine($"Привіт, я {Name}, мені {Age} років");
//     }
// }


// //lesson 2 - task 2
// class BankAccount
// {
//     // 1. field is private because of balance have to be private
//     private decimal _balance;

//     // 2. This property must be public to know who owns it for operations
//     public string Owner { get; init; }

//     // 3. This property must be public because client should able to check his balance
//     public decimal Balance => _balance;

//     // 4. This operation must be public because it is a direct transaction of the client
//     public void Deposit(decimal amount) { _balance += amount; }

//     // 5. This operation must be public because it is a direct transaction of the client
//     public void Withdraw(decimal amount) { _balance -= amount; }

//     // 6. It should be private, because it is an internal logic
//     private void RecalculateInterest()
//     { /* внутрішня логіка */ }
// }

//lesson 2 - task 3

// using System;
// using System.Collections.Generic;
// using System.Linq; 

// string text = "apple banana apple cherry banana apple";

// string[] words = text.Split(' ');

// Dictionary<string, int> wordCounts = new Dictionary<string, int>();

// foreach (string word in words)
// {
//     if (wordCounts.ContainsKey(word))
//     {
//         // Якщо слово вже є в словнику, збільшуємо його лічильник на 1
//         wordCounts[word]++;
//     }
//     else
//     {
//         // Якщо слова ще немає, додаємо його і кажемо, що зустріли 1-й раз
//         wordCounts[word] = 1;
//     }
// }

// var sortedWords = wordCounts.OrderByDescending(pair => pair.Value);

// foreach (var pair in sortedWords)
// {
//     Console.WriteLine($"{pair.Key}={pair.Value}");
// }

//lesson 2 task 4

// using System;
// using System.Collections.Generic;

// // Create 2 groups of students
// HashSet<string> group1 = ["Олег", "Аня", "Петро", "Юля"];
// HashSet<string> group2 = ["Юля", "Максим", "Олег", "Світлана"];

// Console.WriteLine("--- Задача 4: HashSet ---");

// // Students that are in both groups
// HashSet<string> bothGroups = new HashSet<string>(group1);
// bothGroups.IntersectWith(group2);
// Console.WriteLine($"В обох групах: {string.Join(", ", bothGroups)}");

// // Students only from first groups
// HashSet<string> onlyFirstGroup = new HashSet<string>(group1);
// onlyFirstGroup.ExceptWith(group2);
// Console.WriteLine($"Тільки в першій групі: {string.Join(", ", onlyFirstGroup)}");

// // 3. All unique students
// HashSet<string> allUnique = new HashSet<string>(group1);
// allUnique.UnionWith(group2);
// Console.WriteLine($"Всі унікальні студенти: {string.Join(", ", allUnique)}");

//lesson 2 task 5

// using System;

// int a = 5, b = 10;
// Swap(ref a, ref b);
// Console.WriteLine($"a={a}, b={b}"); 

// string x = "hello", y = "world";
// Swap(ref x, ref y);
// Console.WriteLine($"x={x}, y={y}"); 

// static void Swap<T>(ref T first, ref T second)
// {
//     T temp = first;
//     first = second;
//     second = temp;
// }


//lesson 2 task 6

// using System;
// using System.Collections.Generic;

// var plates = new MyStack<string>();
// plates.Push("Тарілка 1");
// plates.Push("Тарілка 2");
// plates.Push("Тарілка 3 (Верхня)");

// Console.WriteLine($"Дивимось на верхню (Peek): {plates.Peek()}"); 
// Console.WriteLine($"Беремо верхню (Pop): {plates.Pop()}");       
// Console.WriteLine($"Чи порожній стек? {plates.IsEmpty}");        


// class MyStack<T>
// {
//     private readonly List<T> _items = new(); 

//     public bool IsEmpty => _items.Count == 0;

//     public void Push(T item) => _items.Add(item); 

//     public T Pop()
//     {
//         T item = Peek(); 
//         _items.RemoveAt(_items.Count - 1);
//         return item;
//     }

//     public T Peek() => IsEmpty 
//         ? throw new InvalidOperationException("Стек порожній!")
//         : _items[^1];
// }

//lesson 2 task 7

// using System;
// using System.Collections.Generic;
// using System.Linq;

// var students = new List<Student>
// {
//     new("Олег", 85),
//     new("Юля", 93),
//     new("Влад", 91),
//     new("Аня", 92),
//     new("Петро", 65),
// };

// var goodStudents = students.Where(s => s.Grade > 80);
// Console.WriteLine("Оцінка > 80:");
// foreach (var s in goodStudents) Console.WriteLine($"- {s.Name}: {s.Grade}");

// var sortedNames = students.OrderByDescending(s => s.Grade).Select(s => s.Name);
// Console.WriteLine("\nІмена від найкращого до найгіршого:");
// Console.WriteLine(string.Join(", ", sortedNames));

// double averageGrade = students.Average(s => s.Grade);
// Console.WriteLine($"\nСередня оцінка: {averageGrade}");

// var topStudent = students.MaxBy(s => s.Grade);
// Console.WriteLine($"\nНайкращий студент: {topStudent?.Name} ({topStudent?.Grade})");

// var groupedStudents = students.GroupBy(s => s.Grade);
// Console.WriteLine("\nГрупування по оцінці:");
// foreach (var group in groupedStudents)
// {

//     var namesInGroup = string.Join(", ", group.Select(s => s.Name));
//     Console.WriteLine($"{{ {group.Key}: [{namesInGroup}] }}");
// }
// record Student(string Name, int Grade);