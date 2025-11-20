using System.Collections;
using System.Collections.ObjectModel;

namespace ADVC_Session2
{  
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Collections
            /*
            collections:-
                -set of data structures
            
            Non-Genaric collections

                1. Type Safety
                    -store Element as object
                    -less user friendly
                    -Exceplict casting Required
                2. Usability
                    -Not User Friendly
                    -Not Recommended
                3. performance
                    -Boxing / unboxing
                    -less Efficient

            Genaric Collections

                1. Type Safety
                    -Enforce Strong Type safety

                2. Usability
                    -User Friendly
                    -Not need to Explict or Boxing - Unboxing

                3. Performance
                    -Effiecnt / Avoid Boxing - Unboxing Casting
            */

            #endregion

            #region Non-Genaric Collections [Array-list]

            // /*
            //     ArrayList :-
            //         - Array of Object
            //         - Cannot Have Size => Detect Size of ArrayList Automatic
            //         - Dynamic Length
            // */

            // ArrayList arrayList = new ArrayList();

            // Console.WriteLine($"Count: {arrayList.Count}, Capacity : {arrayList.Capacity}");

            // arrayList.Add(1);
            // arrayList.Add(2);
            // arrayList.Add(3);
            // arrayList.Add(4);

            // Console.WriteLine($"Count: {arrayList.Count}, Capacity : {arrayList.Capacity}");

            // // By Default when you add Element in ArrayList
            // // CLR Allocate Capacity With 4 


            // arrayList.Add(5);

            // Console.WriteLine($"Count: {arrayList.Count}, Capacity : {arrayList.Capacity}");

            // // CLR Will Allocate New ArrayList of Double of an Old Array

            // arrayList.Add(6);
            // arrayList.Add(7);
            // arrayList.Add(8);
            // Console.WriteLine($"Count: {arrayList.Count}, Capacity : {arrayList.Capacity}");

            // arrayList.Add(9);
            // arrayList.Add(10);
            // Console.WriteLine($"Count: {arrayList.Count}, Capacity : {arrayList.Capacity}");

            // arrayList.TrimToSize();
            // // Deallocate | Realease | Free Unused Space

            // Console.WriteLine($"Count: {arrayList.Count}, Capacity : {arrayList.Capacity}");
           
           
        //    ArrayList arrWithCapacity = new ArrayList(5) {1, 2, 3, "Hossam", 5};
   
        //    Console.WriteLine($"Count: {arrWithCapacity.Count}, Capacity : {arrWithCapacity.Capacity}");

        //    arrWithCapacity.Add(6);
        //    Console.WriteLine($"Count: {arrWithCapacity.Count}, Capacity : {arrWithCapacity.Capacity}");

        //    arrWithCapacity.TrimToSize();
        //    Console.WriteLine($"Count: {arrWithCapacity.Count}, Capacity : {arrWithCapacity.Capacity}");

        //   int Result = SumArrayList(arrWithCapacity);

        //   Console.WriteLine(Result);
            #endregion
        
            #region Genaric Collection
            #region List<T>
            // List<int> Numbers = new List<int>();

            // // Create Object From class 'List<T>' Using ParameterLess CTOR

            // Console.WriteLine($"Count : {Numbers.Count} | Capacity : {Numbers.Capacity}");


            // Numbers.Add(1);

            // // CLR will Generate NewList With Capacity = 4

            // Console.WriteLine($"Count : {Numbers.Count} | Capacity : {Numbers.Capacity}");


            // Numbers.AddRange(new int[] {2, 3, 4});

            // Console.WriteLine($"Count : {Numbers.Count} | Capacity : {Numbers.Capacity}");

            // List<int> NumbersWithCapacity = new List<int>() {1, 2, 3, 4};

            // Console.WriteLine($"Count : {NumbersWithCapacity.Count} | Capacity : {NumbersWithCapacity.Capacity}");

            // Console.WriteLine(SumList(NumbersWithCapacity));
            #endregion
            
            #region List<T> Methods

            List<int> Numbers = new List<int>(10) {1, 2, 3, 4 ,5};

            Numbers.Add(10);
            Numbers.AddRange(20, 30, 40);


            // foreach (int i in Numbers)
            // {
            //     Console.WriteLine(i);
            // }

            #region BinarySearch.

            // int Result = Numbers.BinarySearch(10);
            // Console.WriteLine($"BinarySearch => {Result}");
            
            #endregion
            
            #region Clear()
            // Console.WriteLine($"Count : {Numbers.Count} | Capacity : {Numbers.Capacity}");

            // Numbers.Clear();

            // Console.WriteLine($"Count : {Numbers.Count} | Capacity : {Numbers.Capacity}");

            #endregion
            
            #region GetRange()

            // // Take Shallow Copy of Reference

            // List<int> RangeNumbers = Numbers.GetRange(1, 5);

            // // Get shallow Copy Within Index 1 and 5

            // foreach (int numbers in RangeNumbers)
            //         Console.WriteLine(numbers);
           
            #endregion
            
            #region IndexOf() | LastIndexOf()
            // Console.WriteLine(Numbers.IndexOf(10));
            // Console.WriteLine(Numbers.LastIndexOf(10));
            #endregion 

            #region CopyTo()

            // int[] Arr = new int[15];

            // Numbers.CopyTo(Arr, 0);

            // foreach(int i in Arr)
            //         Console.WriteLine(i);
            #endregion
          
            #region Remove()

            // Console.WriteLine(Numbers.Remove(10));
            // Numbers.RemoveRange(0,3);
            // Numbers.RemoveAt(0);


            // foreach (int i in Numbers)
            // {
            //     Console.WriteLine(i);
            // }
            #endregion
           
            #region AsReadOnly
 
            // ReadOnlyCollection<int> ReadOnly= Numbers.AsReadOnly<int>();
            

            // ReadOnly[0] = 100;  //invalid
            #endregion
           
           
            #endregion
            
            #endregion
        }

        #region Method To sum NonGenaric ArrayList
        public static int SumArrayList(ArrayList arr)
        {
            int sum = 0;
            if(arr != null)
            {
                for(int i = 0; i < arr.Count; i++ )
                {
                    sum += (int ?)arr[i] ?? 0;
                }
            }
            return sum;
        }

        #endregion
    
        #region Method To Sum Genaric Collection Lists<T>
        public static int SumList(List<int> list)
        {
            int sum = 0;

            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    sum += list[i];
                }
            }
            return sum;
        }

        #endregion
    
    }
    
}