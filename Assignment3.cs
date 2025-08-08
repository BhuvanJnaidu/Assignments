using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingments_Bhuvanj
{
    internal class Assignment3
    {
        public static int Calc(int n1, int n2, string Operator)
        {
            switch (Operator)
            {
                case "+": return n1 + n2;
                case "-": return n1 - n2;
                case "*": return n1 * n2;
                case "/": return n1 / n2;
                default:
                    Console.WriteLine("invalid operation");
                    return 0;
            }



        }
        static void Main(string[] args)
        {
            Console.WriteLine("welcome to calc");
            bool choice = true;
            do
            {
                Console.WriteLine("enter the first value");
                int n1 = int.Parse(Console.ReadLine());
                Console.WriteLine("enter the second value");
                int n2 = int.Parse(Console.ReadLine());
                Console.WriteLine("enter the operation to perform \n+\n-\nx\n/");
                string Operator = Console.ReadLine();
                int result = Calc(n1, n2, Operator);
                Console.WriteLine(result);
                Console.WriteLine("press 1 to continue or 2 to exit");
                int n3 = int.Parse(Console.ReadLine());
                choice = n3 == 1 ? true : false;




            }
            while (choice);
        }
    }
}
