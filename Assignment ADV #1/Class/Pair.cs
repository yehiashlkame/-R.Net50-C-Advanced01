using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_ADV__1.Class
{
    internal class Pair<TKey, TValue>
    {
        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public TKey Key { get; set; }
        public TValue Value { get; set; }






    }
}
