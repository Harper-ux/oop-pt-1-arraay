using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //original array
            int[] numbers = { 12, 7, 4, 27, 1, 13, 19, 6, 30, 9, 8 };

            Console.WriteLine("Unsorted array");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i] + "");

                for (int j = 0; j < numbers.Length - i - 1; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        // swap them around
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("Sorted Array");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i] + "");
            }

            Console.ReadLine();
        }
    }
}
