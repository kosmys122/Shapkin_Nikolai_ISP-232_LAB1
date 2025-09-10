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
            //Задание 4
            Console.Write("Введите ваше имя: ");
            string name4 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age4 = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш город: ");
            string siti4 = Console.ReadLine();
            Console.Write("Введите ваше любимое число: ");
            int shislo4 = int.Parse(Console.ReadLine());
            Console.Write("Введите температуру в цельсиях: ");
            double temp4 = double.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine("=== ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
            Console.WriteLine();
            Console.WriteLine($"Привет, {name4}!");
            Console.WriteLine($"Тебе {age4} лет.");
            Console.WriteLine($"В следующем году тебе будет {age4 + 1}.");
            Console.WriteLine();
            Console.WriteLine($"Ты живёшь в городе {siti4}.");
            Console.WriteLine($"Твоё любимое лисло: {shislo4} (в квадрате: {shislo4 * shislo4})");
            Console.WriteLine();
            Console.WriteLine("Температура за окном:");
            Console.WriteLine($"- В Цельсиях: {temp4}C");
            Console.WriteLine($"- В Фаренгейтах: {(temp4 * 9 / 5) + 32}F");
            Console.WriteLine();
            Console.WriteLine("=== КОНЕЦ ПРОФИЛЯ ===");
        }
    }
}
