using System.Text;

namespace Console_educational_project
{
    internal class Program
    {
        delegate int Operation(int a, int b);
        delegate double TempConverter(double celsius);
        static void Main(string[] args)
        {
            {
                Console.OutputEncoding = Encoding.UTF8;
            }
            /*
            int[] numbers = { 1, 2, 3, 4 };
            int a = 5;
            string s = "sss";
            PrintTwice(numbers);   // 2 4 6 8 
            PrintSquare(numbers);  // 1 4 9 16 
            void PrintTwice(int[] arr)
            {
                foreach (int n in arr)
                {
                    Console.Write(n * 2 + " ");
                }
                Console.WriteLine();
            }

            void PrintSquare(int[] arr)
            {
                foreach (int n in arr)
                {
                    Console.Write(n * n + " ");
                }
                Console.WriteLine();
            }
            */
            Operation op = Add;
            Console.WriteLine(op(2, 7));
            int Add(int a, int b)
            {
                return a + b;
            }

            op = Multiply;
            Console.WriteLine(op(2, 7));

            int Multiply(int a, int b)
            {
                return a * b;
            }
            TempConverter converter = ToFarenheit;
            Console.WriteLine($"100 °C в Фаренгейтах :{converter(100)}");
            converter = ToKelvin;
            Console.WriteLine($"100 °C в Кельвинах :{converter(100)}");
            converter = Round10;
            Console.WriteLine($"Округление до десятков 100 :{converter(100.5454)}");
          
            double ToFarenheit(double c)
            {
                return c * 9 / 5 + 32;
            }
            double ToKelvin(double c)
            {
                return c + 273.15;
            }
            double Round10(double c)
            {
                return Math.Round(c / 10) * 10;
            }
            // Задание 1. Объяви делегат TempConverter, который принимает double (градусы Цельсия) и возвращает double.
            // Напиши два метода: ToFahrenheit (формула: c * 9 / 5 + 32) и ToKelvin (формула: c + 273.15).
            // Положи в одну переменную сначала первый метод, потом второй, и переведи 100 °C.
            // Также напиши метод Round10, который округляет до десятков: return Math.Round(c / 10) * 10;
            // и положи этот метод в переменную делегата.
        }
    }
}
