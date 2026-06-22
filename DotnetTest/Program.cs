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

//5
Person person1 = new Person("Nazar", 25);
Person person2 = new Person("Anna", 23);
Person person3 = new Person("George", 32);


person2.Introduce();
person3.Introduce();
class Person
{
    // Властивість Name з init-аксесором
    public string Name { get; init; }

    // Приватне поле для зберігання реального значення віку (backing field)
    private int _age;

    // Властивість Age з валідацією
    public int Age
    {
        get { return _age; }
        set 
        { 
            if (value < 0)
            {
                // Валідація: якщо вік менше 0, можемо або ігнорувати, або викидати помилку
                throw new ArgumentException("Вік не може бути від'ємним!"); 
            }
            _age = value; 
        }
    }

    // Конструктор
    public Person(string name, int age)
    {
        Name = name;
        Age = age; // Тут спрацює наш set і перевірить вік
    }

    public void Introduce()
    {
        Console.WriteLine($"Привіт, я {Name}, мені {Age} років");
    }
}

