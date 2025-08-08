using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace Assingments_Bhuvanj
{
    class oddeven
    {
        public void OddEven(int[] input)
        {
            Console.WriteLine("the even numbers are");
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] % 2 == 0)
                {
                    Console.WriteLine(input[i] + " ");
                }

            }

            Console.WriteLine("the odd numbers are");
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] % 2 != 0)
                {
                    Console.WriteLine(input[i] + "");
                }

            }

        }

    }
    
    internal class Assignment2
    {
        static void Main(string[] args)
        {
            oddeven oe= new oddeven();
            int[] input = { 1, 2, 3, 4, 5, 6, 7 };
            oe.OddEven(input);
        }
    }
}
