using System;
using System.Drawing;


public class Program
{

    static void task1()
    {
        Console.Write("Введіть площу повної поверхні куба (S): ");
        string input = Console.ReadLine();

        if (double.TryParse(input, out double s) && s >= 0)
        {
            double a = Math.Sqrt(s / 6);
            Console.WriteLine($"\nРезультат:");
            Console.WriteLine($"Ребро куба a = {a:F2}");
        }
        else
        {
            Console.WriteLine("Помилка: введіть коректне числове значення площі (S >= 0).");
        }
    }

    static void task2()
    {
        Console.Write("Введіть двозначне число: ");
        if (int.TryParse(Console.ReadLine(), out int number))
        {
            int absNumber = Math.Abs(number);
            if (absNumber >= 10 && absNumber <= 99)
            {
                int firstDigit = absNumber / 10;  
                int secondDigit = absNumber % 10; 
                int sum = firstDigit + secondDigit;

                bool isEven = sum % 2 == 0;

                Console.WriteLine($"Сума цифр ({firstDigit} + {secondDigit}) = {sum}");
                Console.WriteLine(isEven ? "Сума є парною." : "Сума є непарною.");
            }
            else
            {
                Console.WriteLine("Будь ласка, введіть саме двозначне число.");
            }
        }
    }

    static void task3()
    {
        Console.Write("Введіть цілі координати x та y через пробіл: ");
        string input = Console.ReadLine(); 
        string[] parts = input?.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (parts?.Length == 2 && int.TryParse(parts[0], out int x) && int.TryParse(parts[1], out int y))
        {

            Point p = new Point(x, y);
            int absX = Math.Abs(p.X);

            if ((p.Y == 12 && absX <= 12) || (p.Y == absX && p.Y <= 12))
            {
                Console.WriteLine("На межі");
            }
            else if (p.Y < 12 && p.Y > absX)
            {
                Console.WriteLine("Так");
            }
            else
            {
                Console.WriteLine("Ні");
            }
        }
        else
        {
            Console.WriteLine("Помилка: введіть два цілих числа.");
        }
    }

    static void task4() 
   {
       Console.Write("Введіть кількість місяців (m > 0): ");
       if (int.TryParse(Console.ReadLine(), out int m) && m > 0)
       {
         
         DateTime today = DateTime.Now;

       
         DateTime pastDate = today.AddMonths(-m);

          Console.WriteLine($"\nСьогоднішня дата: {today:dd.MM.yyyy}");
          Console.WriteLine($"{m} місяців тому була дата: {pastDate:dd.MM.yyyy}");
       }
       else
       {
          Console.WriteLine("Помилка: введіть ціле число більше за 0.");
       }
    }



    static int Square(int number)
    {
        return number * number;
    }

    static void task5()
    {
        Console.Write("Введіть ціле число для піднесення у квадрат: ");
        if (int.TryParse(Console.ReadLine(), out int n))
        {
            Console.WriteLine($"Квадрат числа {n} = {Square(n)}");
        }
        else
        {
            Console.WriteLine("Помилка: введіть коректне ціле число.");
        }
    }


    static void task6()
    {
        Console.WriteLine("Обчислення виразу для дійсних x, y.");
        Console.Write("Введіть дійсне число x: ");
        double.TryParse(Console.ReadLine(), out double x);

        Console.Write("Введіть дійсне число y: ");
        double.TryParse(Console.ReadLine(), out double y);



        double denom = Math.Pow(y, 2) + 1;

        if (denom == 0)
        {
            Console.WriteLine("Помилка обчислення: ділення на нуль.");
        }
        else
        {
            double num1 = Math.Pow(x+y, 2);
            double num2 = 5 + x + Math.Pow(y, 2);
            double result = num1 - (num2 / denom);
            Console.WriteLine($"Результат: {result:F4}");
        }
    }



   
        public static double GetEdge(double s) => Math.Sqrt(s / 6);


        public static int GetSum(int number)
        {
            int abs = Math.Abs(number);
            return (abs / 10) + (abs % 10);
        }
        public static bool IsSumEven(int sum) => sum % 2 == 0;


        public static string CheckPoint(int x, int y)
        {
            int absX = Math.Abs(x);
            if ((y == 12 && absX <= 12) || (y == absX && y <= 12)) return "На межі";
            if (y < 12 && y > absX) return "Так";
            return "Ні";
        }


    static void Main()
    { 
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        task1();
        task2();
        task3();
        task4();
        task5();
        task6();

    }
}