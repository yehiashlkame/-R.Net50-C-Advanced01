using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_ADV__1.Class


{
    internal class SafeList<T>
    {

        List<T> items = new List<T>();

        public void Add(T item) { items.Add(item); }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
                return default(T);

            return items[index];
        }
    }

}
