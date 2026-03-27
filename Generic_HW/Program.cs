using System;
using System.Collections.Generic;
using System.Numerics;

namespace Generic_HW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = MyMin<int>(2, 4, 20);
            int num = MyMax<int>(2, 4, 20);
            Console.WriteLine($"Max: {num}");
            Console.WriteLine($"Min: {n}");

            int[] numbers = { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Sum: {SumArray(numbers)}");

            var stack = new MyStack<int>();
            stack.Push(10);
            stack.Push(20);
            Console.WriteLine($"Stack Peek: {stack.Peek()}"); 
            Console.WriteLine($"Stack Pop: {stack.Pop()}");   
            Console.WriteLine($"Stack Count: {stack.Count}"); 

            var queue = new MyQueue<string>();
            queue.Enqueue("A");
            queue.Enqueue("B");
            Console.WriteLine($"Queue Peek: {queue.Peek()}"); 
            Console.WriteLine($"Queue Dequeue: {queue.Dequeue()}"); 
            Console.WriteLine($"Queue Count: {queue.Count}"); 

            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            var filtered = FilterByTwoCriteria(arr, x => x > 3, x => x % 2 == 0);
            Console.WriteLine("Filtered:");
            foreach (var item in filtered)
                Console.WriteLine(item); 
        }

        public static T MyMax<T>(T n1, T n2, T n3) where T : IComparable<T>
        {
            T max = n1;
            if (n2.CompareTo(max) > 0) max = n2;
            if (n3.CompareTo(max) > 0) max = n3;
            return max;
        }

        public static T MyMin<T>(T n1, T n2, T n3) where T : IComparable
        {
            T min = n1;
            if (n2.CompareTo(min) < 0) min = n2;
            if (n3.CompareTo(min) < 0) min = n3;
            return min;
        }

        public static T SumArray<T>(T[] arr) where T : INumber<T>
        {
            T sum = T.Zero;
            foreach (var item in arr) sum += item;
            return sum;
        }

        public class MyStack<T>
        {
            private List<T> items = new List<T>();

            public void Push(T item) => items.Add(item);

            public T Pop()
            {
                if (items.Count == 0) throw new InvalidOperationException("Stack is empty");
                T item = items[^1];
                items.RemoveAt(items.Count - 1);
                return item;
            }

            public T Peek()
            {
                if (items.Count == 0) throw new InvalidOperationException("Stack is empty");
                return items[^1];
            }

            public int Count => items.Count;
        }

        public class MyQueue<T>
        {
            private List<T> items = new List<T>();

            public void Enqueue(T item) => items.Add(item);

            public T Dequeue()
            {
                if (items.Count == 0) throw new InvalidOperationException("Queue is empty");
                T item = items[0];
                items.RemoveAt(0);
                return item;
            }

            public T Peek()
            {
                if (items.Count == 0) throw new InvalidOperationException("Queue is empty");
                return items[0];
            }

            public int Count => items.Count;
        }

        public static IEnumerable<T> FilterByTwoCriteria<T>(IEnumerable<T> collection,
            Predicate<T> predicate1, Predicate<T> predicate2)
        {
            foreach (var item in collection)
            {
                if (predicate1(item) && predicate2(item))
                    yield return item;
            }
        }
    }
}