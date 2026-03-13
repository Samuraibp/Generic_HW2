namespace Generic_HW
{
    internal class Program
    {
        static void Main(string[] args)
        {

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
