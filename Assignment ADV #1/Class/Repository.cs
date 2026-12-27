using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_ADV__1.Class
{
    internal interface IRepository<T>
    {
        public void Add(T item);
        public void ShowAll();
    }
    class Repository<T> : IRepository<T>
    {
        List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void ShowAll()
        {
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }

    }

   




}
