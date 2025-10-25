using ClassLibrary1;
using System.Collections;
using System.Diagnostics.Metrics;
namespace ADV_1
{
    public class Program
    {
        static void RunAssignment1() 
        { 
            Console.WriteLine("--- Testing Integer (int) Range ---");
            Range<int> intRange = new Range<int>(5, 15);
            int testValue1 = 10;
            Console.WriteLine($"Is {testValue1} within the range (5-15)? : {intRange.IsInRange(testValue1)}");
            int testValue2 = 20;
            Console.WriteLine($"Is {testValue2} within the range (5-15)? : {intRange.IsInRange(testValue2)}");
            Console.WriteLine($"Range Length: {intRange.Length()}");
            Console.WriteLine("\n--- Testing Double Range ---");
            Range<double> doubleRange = new Range<double>(1.5, 10.5);
            double testValue3 = 7.25;
            Console.WriteLine($"Is {testValue3} within the range (1.5-10.5)? : {doubleRange.IsInRange(testValue3)}");
            Console.WriteLine($"Range Length: {doubleRange.Length()}");

        }
        static void RunAssignment2()
        {
            ArrayList myList = new ArrayList() { 1, "Hello", 3.14, 'A', "World" };
            Console.Write("Original list: ");
            PrintArrayList(myList);
            ArrayListUtils.ReverseInPlace(myList);
            Console.Write("Reversed list: ");
            PrintArrayList(myList);

        }
        static void PrintArrayList(ArrayList list)
        {
            Console.Write("[");

            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i]);


                if (i < list.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }
        static void RunAssignment3()
        {
            List<int> originalList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            PrintIntList(originalList, "Original List: ");
            List<int> evenList = ListUtils.GetEvenNumbers(originalList);
            PrintIntList(evenList, "Even Numbers List: ");

        }
        static void PrintIntList(List<int> list, string title)
        {
            
            Console.Write(title);

            Console.Write("["); 


            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i]); 


                if (i < list.Count - 1)
                {
                    Console.Write(", "); 
                }
            }
            Console.WriteLine("]");
        }
        static void RunAssignment4()
        {
            FixedSizeList<string> list = new FixedSizeList<string>(3);
            Console.WriteLine($"List created with capacity: {list.Capacity}");
            try
            {
                list.Add("Apple"); 
                list.Add("Banana");
                list.Add("Orange"); 
                Console.WriteLine("Successfully added 3 items."); 
                Console.WriteLine($"Current item count: {list.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
            try
            {
                string item = list.Get(1);
                Console.WriteLine($"Item at index 1: {item}"); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
            Console.WriteLine("\nTrying to add 'Mango' (should fail)...");
            try
            {
                list.Add("Mango"); 
                Console.WriteLine("Error: Added 'Mango' successfully (This shouldn't happen).");
            }
            catch (InvalidOperationException ex)
            {   
                Console.WriteLine($"CAUGHT ERROR: {ex.Message}");
            }
            Console.WriteLine("\nTrying to get item at index 3 (should fail)...");
            try
            {
                list.Get(3);
                Console.WriteLine("Error: Got item at index 3 (This shouldn't happen).");
            }
            catch (IndexOutOfRangeException ex) 
            {
                Console.WriteLine($"CAUGHT ERROR: {ex.Message}");
            }
            Console.WriteLine("\nTrying to get item at index -1 (should fail)...");
            try
            {
                list.Get(-1); 
                Console.WriteLine("Error: Got item at index -1 (This shouldn't happen).");
            }
            catch (IndexOutOfRangeException ex) 
            {
                Console.WriteLine($"CAUGHT ERROR: {ex.Message}");
            }
        }
        static void RunAssignment5()
        {
            string test1 = "google";
            string test2 = "aabbcc";
            string test3 = "hello";
            string test4 = "advanced";
            int index1 = StringUtils.FindFirstNonRepeatedChar(test1);
            Console.WriteLine($"String: '{test1}' -> First non-repeated index: {index1}");
            int index2 = StringUtils.FindFirstNonRepeatedChar(test2);
            Console.WriteLine($"String: '{test2}' -> First non-repeated index: {index2}");
            int index3 = StringUtils.FindFirstNonRepeatedChar(test3);
            Console.WriteLine($"String: '{test3}' -> First non-repeated index: {index3}");
            int index4 = StringUtils.FindFirstNonRepeatedChar(test4);
            Console.WriteLine($"String: '{test4}' -> First non-repeated index: {index4}");
        }
        static void Main(string[] args)
        {
            //Console.WriteLine("======= Running Assignment 3 (Range<T>) =======");
            //RunAssignment1();
            //Console.WriteLine("======= Running Assignment 3 (Reverse ArrayList) =======");
            //RunAssignment2();
            //Console.WriteLine("======= Running Assignment 3 (Get Even Numbers) =======");
            //RunAssignment3();
            //Console.WriteLine("======= Running Assignment 3 (FixedSizeList) =======");
            //RunAssignment4();
            Console.WriteLine("======= Running Assignment 5 (First Non-Repeated Char) =======");
            RunAssignment5();
        }
        
    }
}
