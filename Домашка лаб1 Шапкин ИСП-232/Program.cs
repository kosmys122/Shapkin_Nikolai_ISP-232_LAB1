namespace Домашка_лаб1_Шапкин_ИСП_232
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            Console.Write("Число а= ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Число b= ");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine($"Сумма {a + b}");
            Console.WriteLine($"Разность {a - b}");
            Console.WriteLine($"Произведение {a * b}");
            Console.WriteLine($"Частное {a / b}");
            //Задание 2
            Console.Write("Введите ваше имя: ");
            string name2 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age2 = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш любимый язык программирования: ");
            string lang2 = Console.ReadLine();
            Console.WriteLine($"Привет, {name2}!");
            Console.WriteLine($"Тебе {age2} лет");
            Console.WriteLine($"Твой любимый язык программирования — {lang2}. ");
            //Задание 3
            int x3 = 5;
            Console.Write("Число а= ");
            int a3 = int.Parse(Console.ReadLine());
            Console.Write("Число b= ");
            int b3 = int.Parse(Console.ReadLine());
            Console.Write("Число c= ");
            int c3 = int.Parse(Console.ReadLine());
            int fun = a3 * x3 * x3 + b3 * x3 + c3;
            Console.WriteLine(fun);
        }
    }
}
