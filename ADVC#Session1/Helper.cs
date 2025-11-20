using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVC_Session1
{
    internal static class Helper<T> where T : IEquatable<T>, IComparable<T>
    {
        #region SwapExample
        // f 7alt method genaric 

        // public static void Swap<T>(ref T x, ref T y)

        //mkrra fhnsta5dm genaric
        public static void Swap(ref T x, ref T y)
        {
            T Temp = x;
            x = y;
            y = Temp;
        }

        // public static void Swap(ref decimal x, ref decimal y)
        // {
        //     decimal Temp = x;
        //     x = y;
        //     y = Temp;
        // } 
        // public static void Swap(ref Point x, ref Point y)
        // {
        //     Point Temp = x;
        //     x = y;
        //     y = Temp;
        // }

        #endregion

        #region Linear Search Example
        public static int LinearSearch(T[] arr, T value)
        {
            if (arr is not null && arr.Length > 0 && value is not null)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    // 48al 3 == bta3 obj
                    // operand == not applied
                    if (value.Equals(arr[i]))
                        return i;
                }
            }
            return -1;
        }

        #endregion

        #region Bubble sort Generic Example

        public static void BubbleSort(T[] Arr)
        {
            if (Arr != null)
            {
                for (int i = 0; i < Arr.Length; i++)//arr => 10, 5, 7, 4
                {
                    for (int j = 0; j < Arr.Length - 1 - i; j++)
                    {
                        if (Arr[j].CompareTo(Arr[j + 1]) > 0)
                        {
                            Helper<T>.Swap(ref Arr[j + 1], ref Arr[j]);
                        }
                    }
                }
            }
            else
            {
                return;
            }
        }

        #endregion   

    }
}