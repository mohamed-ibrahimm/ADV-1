using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class FixedSizeList<T>
    {
        private T[] items;
        private int count;
        public int Capacity { get { return items.Length; } }
        public int Count { get { return count; } }
        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
            {
               
                throw new ArgumentException("Capacity must be greater than zero.");
            }
            items = new T[capacity];
            count = 0;
        }
        public void Add(T item)
        {
            
            if (count >= Capacity)
            {
                throw new InvalidOperationException("List is full. Cannot add more items.");
            }
            items[count] = item;
            count++;
        }
        public T Get(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new IndexOutOfRangeException($"Index is out of range. Must be between 0 and {count - 1}.");
            }
            return items[index];
        }
    }
}
