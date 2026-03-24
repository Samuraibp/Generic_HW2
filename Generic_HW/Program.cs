using System.Numerics;

namespace Generic_HW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = MyMin<int>(2, 4, 20);
            int num = MyMax<int>(2, 4, 20);
            Console.WriteLine(num);
            Console.WriteLine(n);
        }





        
    


        public static T SumArray<T>(T[] arr) where T : INumber<T>
        {
            T sum = T.Zero;
            foreach (var item in arr)
            {
                sum += item;
            }
            return sum;
        }
        public static T MyMin<T>(T n1, T n2, T n3) where T : IComparable
        {
            T min = n1;
            if (n2.CompareTo(min) < 0)
                min = n2;
            if (n3.CompareTo(min) < 0)
                min = n3;
            return min;

        }

        public static T MyMax<T>(T n1, T n2, T n3) where T : IComparable<T>
        {
            T max = n1;

            if (n2.CompareTo(max) > 0)
                max = n2;

            if (n3.CompareTo(max) > 0)
                max = n3;

            return max;
        }
    }
}

