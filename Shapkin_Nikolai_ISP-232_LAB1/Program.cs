namespace lab1 
{
    internal class lab1
    {
        static void Main()
        {
            //Задание 1
            string game = "Minecraft";
            int shislo = 5;
            double Pi = 3.1415;
            string bykva = "ъ";
            Console.WriteLine($"Ваша любимая игра {game}");
            Console.WriteLine($"Ваша любимая цифра {shislo}");
            Console.WriteLine($"Значение числа пи {Pi}");
            Console.WriteLine($"Ваша любимая буква алфавита {bykva}");
            //Задание 2
            Console.WriteLine("I");
            Console.WriteLine("need");
            Console.WriteLine("more");
            Console.WriteLine("power!");
            //Задание 3
            var a = '"';
            Console.WriteLine(a + "Hello There" + a);
            //Задание 4
            Console.Write("Стоимость монитора:");
            int mon = int.Parse(Console.ReadLine());
            Console.Write("Стоимость системного блока:");
            int sys = int.Parse(Console.ReadLine());
            Console.Write("Стоимость клавиатуры:");
            int klava = int.Parse(Console.ReadLine());
            Console.Write("Стоимость мыши:");
            int mouse = int.Parse(Console.ReadLine());
            int itog = ((mon + sys + klava + mouse) * 3);
            Console.WriteLine(itog);
            //Задание 5
            Console.Write("a= ");
            int a5 = int.Parse(Console.ReadLine());
            Console.Write("b= ");
            int b5 = int.Parse(Console.ReadLine());
            int otv = (3 * ((a5 + b5) * (a5 + b5) * (a5 + b5)) + 275 * b5 * b5 - 127 * a5 - 41);
            Console.WriteLine(otv);
        }
    }
}