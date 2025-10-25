using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class StringUtils
    {
        public static int FindFirstNonRepeatedChar(string input)
        {
            Dictionary<char, int> charCounts = new Dictionary<char, int>();
            foreach (char c in input)
                if (charCounts.ContainsKey(c))
                {
                    charCounts[c]++;
                }
                else
                {
                    charCounts.Add(c, 1);
                }
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (charCounts[c] == 1)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
