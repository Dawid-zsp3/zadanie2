using static System.Runtime.InteropServices.JavaScript.JSType;

namespace zadanie1
{
    internal class Program
    {
        static private int max(int a, int b)
        {
            if (a > b)
            {

                return a;

            }
            else
            {
                return b;
            }

        

        }
        static void Main(string[] args)
        {
            Console.WriteLine(max(5, 3));
            Console.WriteLine(max(12, 4));
            Console.WriteLine(max(10, 3));

        }
    }
}