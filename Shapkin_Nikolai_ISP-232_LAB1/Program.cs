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
            //Задание 6
            Console.Write("Введите ваше имя: ");
            string name6 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age6 = int.Parse(Console.ReadLine());
            char q = '"';
            Console.WriteLine($"{q}Привет {name6}{q}");
            Console.WriteLine($"{q}Сейчас тебе {age6} лет.{q}");
            Console.WriteLine($"{q}В следующем году тебе будет {age6 + 1}.{q}");
            //Задание 7
            Console.Write("Введите ваше имя: ");
            string name7 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age7 = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш город: ");
            string siti7 = Console.ReadLine();
            Console.WriteLine($"Привет, {name7}! Тебе {age7} лет и ты живёшь в городе {siti7}.");
            //Задание 8
            Console.Write("Введите температуру в градусах Цельсия: ");
            double temp = double.Parse(Console.ReadLine());
            Console.WriteLine((temp * 9 / 5) + 32);
        }
    }
}