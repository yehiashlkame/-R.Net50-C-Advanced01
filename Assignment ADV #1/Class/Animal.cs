using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_ADV__1.Class
{
    class Animal { }
    class Dog : Animal { }

    interface IProducer<out T> { T Get(); }

    class DogProducer : IProducer<Dog>
    {
        public Dog Get() { return new Dog(); }
    }

    interface IConsumer<in T>
    {
        void Consume(T item);    
                                  
    }


}
