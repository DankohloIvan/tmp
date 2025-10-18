using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_3_ClassWork_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            //Console.WriteLine(mulRange(1, 10));
            // 2
            //Console.WriteLine(isFibonachi(9));
            //Console.WriteLine(isFibonachi(3));
            // 3 
            int[] array = new int[] { 4, 6, 3, 9, 7, 5 };
            Sort(array);
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }
        }

        static int mulRange(int first, int last)
        {
            int p = 1;
            for (int i = first; i <= last; i++)
            {
                p *= i;
            }
            return p;
        }

        // 2

        static int generateFibNum(int index)
        {
            if (index <= 1)
            {
                return index;
            }
            return generateFibNum(index - 1) + generateFibNum(index - 2);
        }

        static bool isFibonachi(int number)
        {
            if (number < 0)
            {
                return false;
            }

            int a = 0;
            int b = 1;

            while (a <= number)
            {
                if (a == number)
                {
                    return true;
                }

                int next = a + b;
                a = b;
                b = next;
            }

            return false;
        }

        // 3

        static void swap(ref int a, ref int b)
        {
            int tmp = a;
            a = b;
            b = tmp;
        }

        static void Sort(int[] arr)
        {
            int lenght = arr.Length;
            for (int i = 0; i < lenght - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < lenght - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        swap(ref arr[j], ref arr[j + 1]);
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }
    }
}
