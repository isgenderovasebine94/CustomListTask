using System;
using CustomListTask.Models;
using CustomListTask.Collections;

namespace CustomListTask
{
    class Program
    {
        static void Main()
        {
            try
            {
                Human h1 = new Human("Sebine", "Isgenderova", 25);
                Human h2 = new Human("Solmaz", "Ceferquliyeva", 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            CustomList<int> list = new CustomList<int>();
            list.Add(10);
            list.Add(20);

            Console.WriteLine(list.Contains(10));
            Console.WriteLine(list.Count());

            try
            {
                list.Remove(30);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            list.Clear();

            Console.WriteLine(list.Count());
        }
    }
}

