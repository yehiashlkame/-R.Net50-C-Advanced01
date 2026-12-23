using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_ADV__1.Class
{
    internal class Container<T>
    {
        private T[] Items;

        public Container(int Capacity)
        {
            Items = new T[Capacity];
        }

        public int Top;
        public int Count => Top;

        //-------------------------------------------

        public void Push (T item) 
        {
            if (Top < Items.Length)
            {
                Items[Top++] = item;
            }
        }

        public T Pop()
        {
            if (Top > 0)
            {
                return Items[Top--];
            }
            return default;
        }







    }
}
