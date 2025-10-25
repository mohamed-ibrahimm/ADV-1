using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class ListUtils
    {
        public static List<int> GetEvenNumbers(List<int> inputList)
        {
            List<int> evenNumbers = new List<int>();
            foreach (int num in inputList)
            {
                if (num % 2 == 0)
                {
                    evenNumbers.Add(num);
                }
            }
            return evenNumbers;
        }
    }
}
