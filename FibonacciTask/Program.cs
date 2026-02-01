using System.Text;

namespace FibonacciTask
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding=Encoding.UTF8;

            Console.Write("Введіть номер числа Фібоначчі: ");
            int n = int.Parse(Console.ReadLine());

            long result = FibonacciCalc.Fib(n);
            Console.WriteLine("Результат: " + result);
        }
    }

    public static class FibonacciCalc
    {
        public static long Fib(int n)
        {
            if (n <= 0)
                throw new ArgumentException("Номер має бути >= 1");

            if (n == 1) return 0;
            if (n == 2) return 1;

            return Fib(n - 1) + Fib(n - 2);
        }
    }
}
