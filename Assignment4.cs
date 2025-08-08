using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingments_Bhuvanj
{
    internal class Assignment4
    {
        public static void ArrayOP()
        {
            Console.WriteLine("ENTER THE DATATYPE OF ARRAY  FROM INT,FLOAT,DOUBLE");
            string datatype =  Console.ReadLine().ToLower();
            Console.WriteLine("enter the array size");
            int n=int.Parse(Console.ReadLine());
            switch (datatype)
            {
                case "int":
                    {
                        int[] arr = new int[n];
                        for (int i = 0; i < n; i++)
                        {
                            arr[i] = int.Parse(Console.ReadLine());

                        }
                        Console.WriteLine(string.Join(",", arr));

                        break;
                    }
                case "float":
                    {
                        float[] arr = new float[n];
                        for (int i = 0; i < n; i++)
                        {
                            arr[i] = float.Parse(Console.ReadLine());
                        }
                        Console.WriteLine(string.Join(",", arr));
                        break;
                    }
                case "double":
                    {
                        double[] arr = new double[n];
                        for (int i = 0; i < n; i++)
                        {
                            arr[i] = double.Parse(Console.ReadLine());
                        }
                        Console.WriteLine(string.Join(",", arr));
                        break;
                    }
                default:
                    {
                        Console.WriteLine("invalid");
                        break;
                    }




            }
        }
        static void Main(string[] args)
        {
            ArrayOP();
        }
    }
}
