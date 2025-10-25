using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class ArrayListUtils
    {
        public static void ReverseInPlace(ArrayList list)
        {
            int start = 0;
            int end = list.Count - 1;
            while (start < end)
            {
                object temp = list[start];

                list[start] = list[end];
                list[end] = temp;
                start++;
                end--;
            }
        }
        public void PrintArrayList(ArrayList list)
        {
            Console.Write("[");
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i]); 

                if (i < list.Count - 1)
                {
                    Console.Write(", "); 
                }
                Console.WriteLine("]");
            }
        }
    }
}
