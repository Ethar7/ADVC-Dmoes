namespace ADVC_Session1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Genarics

            #region swap
            // // swap => Between 2 nums
            // // swap => Between 2 Decimal nums
            // // swap => Between 2 Point(x, y)

            // int a = 10, b = 20;
            // Console.WriteLine($"A = {a}");
            // Console.WriteLine($"B = {b}");

            // Console.WriteLine("=============================");

            // Helper<int>.Swap(ref a, ref b);

            // Console.WriteLine($"A = {a}");
            // Console.WriteLine($"B = {b}");

            // Console.WriteLine("=============================");

            // decimal d = 20.12M, c = 10.11M;

            // Console.WriteLine($"c = {c}");
            // Console.WriteLine($"d = {d}");

            // Console.WriteLine("=============================");
            // //f 7alt class <T>
            // Helper<decimal>.Swap(ref c, ref d);
            // // f7alt method <T>
            // // Helper.Swap(ref c, ref d);

            // Console.WriteLine($"c = {c}");
            // Console.WriteLine($"d = {d}");

            // Console.WriteLine("=============================");
            // Point p1 = new Point(2, 3);
            // Point p2 = new Point(5, 4);

            // Console.WriteLine($"{p1}, {p2}");

            // Console.WriteLine("=============================");
            // // 5d point pdlha bwa7da tanya
            // Helper<Point>.Swap(ref p1, ref p2);

            // Console.WriteLine($"{p1}, {p2}");

            #endregion


            #region LINEAR SEARCH

            // by3adi w bykarn lkym de ble 2na bstha
            // int[] Numbers = { 5, 8, 9, 1, 3, 4, 6, 2 };

            // int Result = Helper<int>.LinearSearch(Numbers, 4);

            // Console.WriteLine($"{Result}"); // mawgood f index 5
            #endregion

            #endregion

            #region Equal and gethashcode 
            // Employee E1 = new Employee(10, "Hossam", 10000);

            // Employee E2 = new Employee(10, "Hossam", 10000);

            // if (E1 == E2)
            //     Console.WriteLine("Equals");
            // else
            //     Console.WriteLine("Not Equals");

            // // By Default '==' => compare with reference

            // Console.WriteLine("===========================");
            // if (E1.Equals(E2)) // compare with object state (values)
            //     Console.WriteLine("Equals");
            // else
            //     Console.WriteLine("NOtEquals");

            // Console.WriteLine($"E1 : {E1.GetHashCode()}");
            // Console.WriteLine($"E2 : {E2.GetHashCode()}");
            // // 2 bnafs address da m4 m3nah 2n l2neen by4awrw 3 b3d hwa 1 by4awr 3 mkan 2 bs l2 fmakneen m5talfeen f memory

            // Console.WriteLine(Object.ReferenceEquals(E1, E2));

            // false => 2 m4 obj wa7d
            #endregion

            #region  IEquatable

            // Employee[] emps =
            // {
            //     new Employee(10, "Ahmed", 10000),
            //     new Employee(20, "sara", 5000),
            //     new Employee(30, "Ali", 7000),
            //     new Employee(40, "Manar", 4000),
            // };

            // Employee E1 = new Employee(30, "Ali", 7000);
            // int Result = Helper<Employee>.LinearSearch(emps, E1);

            // Console.WriteLine($"{Result}");

            // Console.WriteLine(Result);
            #endregion

            #region Genaric Bubble Sort

            // Employee[] emps =
            // {
            //     new Employee(10, "Ahmed", 10000),
            //     new Employee(20, "sara", 5000),
            //     new Employee(30, "Ali", 7000),
            //     new Employee(40, "Manar", 4000),
            // };
            
            // Helper<Employee>.BubbleSort(emps);

            // foreach (var emp in emps)
            // {
            //     Console.WriteLine(emp);
            // }

            #endregion
        
            
        }
    }
}
