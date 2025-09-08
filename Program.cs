using System;

namespace Program 
{
    class Program 
    {
        static void Main(string[] args) 
        {
            //Задание 1
            /*
            Console.Write("Введите число: ");
            int a = Convert.ToInt32(Console.ReadLine());
            if(a%2==0) {
                Console.WriteLine("Оно чётное");
            }
            else {
                Console.WriteLine("Не чётное");
            }
            */

            //Задание 2
            /*
            Console.Write("Введите pass: ");
            string? a = Convert.ToString(Console.ReadLine());
            Console.Write("Повторите pass: ");
            string? b = Convert.ToString(Console.ReadLine());
            if (a==b) {
                Console.WriteLine("Пароль принят");
            }
            else {
                Console.WriteLine("Пароль не принят");
            }
            */

            //Задание 3
            /*
            Console.Write("Введите четырёхзначное число: ");
            int a = Convert.ToInt32(Console.ReadLine());

            if (a >= 1000 && a <= 9999) {
                int b = a / 1000;
                int c = (a / 100) % 10;
                int d = (a / 10) % 10;
                int f = a % 10;

                if (b + f == c - d) {
                    Console.WriteLine("ДА");
                }
                else {
                    Console.WriteLine("Нет");
                }
            }
            else {
                Console.WriteLine("Число не четырёхзначное");
            }
            */

            //Задание 4
            /*
            Console.Write("Введите возрост: ");
            int age = Convert.ToInt32(Console.ReadLine());
            if(age>=18) {
                Console.WriteLine("Доступ разрешен");
            }
            else {
                Console.WriteLine("Доступ запрещен");
            }
            */

            /*
            Console.Write("Введите первое число: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите второе число: ");
            int b = Convert.ToInt32(Console.ReadLine());
            if(a>b) {
                Console.WriteLine(b);
            }
            else {
                Console.WriteLine(a);
            }
            */

            //Задание 6
            /*
            Console.Write("Введите число: ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите второе число: ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите знак: ");
            string? znak = Convert.ToString(Console.ReadLine());
            switch (znak) {
                case "+":
                    Console.WriteLine($"{num}+{num1}={num + num1}");
                    break;
                case "-":
                    Console.WriteLine($"{num}-{num1}={num - num1}");
                    break;
                case "*":
                    Console.WriteLine($"{num}*{num1}={num * num1}");
                    break;
                case "/":
                    Console.WriteLine($"{num}/{num1}={num / num1}");
                    break;
            }
            */
        }
    }
}