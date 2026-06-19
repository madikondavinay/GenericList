using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List <int> numbers= new List<int>();
            numbers.Add(10);
            numbers.Add(50);
            numbers.Add(20);
            numbers.Add(30);
            numbers.Add(40);
            Console.WriteLine("numbers  in the list");
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }
            numbers.Sort();
            Console.WriteLine("After sorting");
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }
            numbers.Remove(30);
            Console.WriteLine("After removing");
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Total numbers of elements in the list " + numbers.Count);
            Console.WriteLine("Contains 20" + numbers.Contains(20));
            numbers.Clear();
            Console.WriteLine("Total number of elements after clearing the list" + numbers.Count);

        }
    }
}
