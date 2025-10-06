using System;

namespace RootLocalization
{
    class Program
    {
        public static double f(double x)
        {
            return x * x - 4;
        }

        static void Main(string[] args)
        {
            double a, b, step;
            double x1, x2, y1, y2;
            bool foundRoot = false;
            Console.WriteLine("Введіть початок інтервалу табулювання:");
            a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введіть кінець інтервалу табулювання:");
            b = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введіть крок табулювання:");
            step = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("{0,10}  {1,15}", "x", "f(x)");
            x1 = a;
            y1 = f(x1);
            Console.WriteLine("{0,10:F4}  {1,15:F6}", x1, y1);

            for (double x = a + step; x <= b; x += step)
            {
                x2 = x;
                y2 = f(x2);
                Console.WriteLine("{0,10:F4}  {1,15:F6}", x2, y2);
                if (y1 * y2 < 0)
                {
                    Console.WriteLine("\nінтервал локалізації кореня: [{0:F4}, {1:F4}]", x1, x2);
                    foundRoot = true;
                }
                else if (Math.Abs(y2) < 0.0001)
                {
                    Console.WriteLine("\nТочка x = {0:F4} є коренем", x2);
                    foundRoot = true;
                }

                x1 = x2;
                y1 = y2;
            }

            if (!foundRoot)
            {
                Console.WriteLine("\nна цьому діапазоні коренів немає.");
            }

            Console.WriteLine("\nНатисніть Enter для завершення...");
            Console.ReadLine();
        }
    }
}