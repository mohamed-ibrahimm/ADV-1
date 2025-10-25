using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Range<T> where T : IComparable<T>
    {
        public T Minimum { get; }
        public T Maximum { get; }
        public Range(T min, T max)
        {        
            Minimum = min; 
            Maximum = max;
        }
        public bool IsInRange(T value)
        {
            bool isAboveMin = value.CompareTo(Minimum) >= 0;
            bool isBelowMax = value.CompareTo(Maximum) <= 0;
            return isAboveMin && isBelowMax;
        }
        public dynamic Length()
        {
            dynamic min = Minimum; 
            dynamic max = Maximum;
            return max - min;
        }
    }
}
