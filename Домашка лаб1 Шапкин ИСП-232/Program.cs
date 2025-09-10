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
        }
    }
}
