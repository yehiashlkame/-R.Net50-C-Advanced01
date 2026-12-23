using Assignment_ADV__1.Class;

namespace Assignment_ADV__1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Assignment Advanced #1");

            #region Q1
            // Generic Class is a class that can work with different data types using a type parameter T
            //Why use generics =
            //1) Reuse the same code with different data types.
            //2) Avoid code duplication.
            //3) Provide type safety 
            #endregion

            Console.WriteLine("--------------------------");

            #region Q2
            Container<int> numbers = new Container<int>(5);
            numbers.Push(1);
            numbers.Push(2);
            numbers.Push(3);
            Console.WriteLine(numbers.Count);
            numbers.Pop();
            #endregion

            Console.WriteLine("--------------------------");

            #region Q3

            //Multiple Type Parameters means using more than one generic type parameter in the same class or method
            //allowing each parameter to represent a different data type.

            Pair<int, string> pair = new Pair<int, string>(200, "Yehia");

            Console.WriteLine(pair.Key);
            Console.WriteLine(pair.Value);
            #endregion
            Console.WriteLine("--------------------------");
            #region Q4

            //Utility<int> utility = new Utility<int>();

            int a = 1;
            int b = 2;


            Console.WriteLine(a);
            Console.WriteLine(b);
            Utility.Swap(ref a, ref b);
            Console.WriteLine("------After Swap----------");
            Console.WriteLine(a);
            Console.WriteLine(b);
            #endregion

            Console.WriteLine("--------------------------");

            #region Q5

            #endregion

            Console.WriteLine("--------------------------");

            #region Q6
            // Generic interface is an interface that has a type parameter like <T>.
            //It defines the methods, and the class that implements it can use them with any data type.

            IRepository<string> names = new Repository<string>();
            names.Add("Yehia");
            names.Add("Farah");
            names.ShowAll();

            #endregion

            Console.WriteLine("--------------------------");

            #region Q7
            //It means T must be a value type, like int, double or bool.
            static void Print<T>(T value) where T : struct
            {
                Console.WriteLine(value);
            }

            Print(10);
            #endregion

            Console.WriteLine("--------------------------");

            #region Q8
            //It means T must be a reference type, like string
            static void Print2<T>(T value) where T : class
            {
                Console.WriteLine(value);
            }
            Print2("Hello");

            #endregion

            Console.WriteLine("--------------------------");

            #region Q9
            // new() constraint requires a generic type to have a public parameterless constructor.
            static T Create<T>() where T : new()
            {
                return new T();
            }


            #endregion

            Console.WriteLine("--------------------------");

            #region Q10
            //The interface constraint requires a generic type to implement a specific interface.
            static void Show<T>(T obj) where T : IPrintable
            {
                obj.Print();
            }

            #endregion

            Console.WriteLine("--------------------------");

            #region Q11
            //The base class constraint requires a generic type to inherit from a specific base class.
            static void Show2<T>(T obj) where T : Animal
            {

            }

            #endregion

            Console.WriteLine("--------------------------");
            #region Q12
            //Multiple constraints can be applied using commas in the where clause.
            static void Print3<T>(T obj) where T : Person, IPrintable, new()
            {
            }

            #endregion
            Console.WriteLine("--------------------------");

            #region Q13
            //The default keyword returns the default value of a generic type.

            static T GetDefault<T>()
            {
                return default(T);
            }

            #endregion
            Console.WriteLine("--------------------------");

            #region Q14

            SafeList<int> list = new SafeList<int>();
            list.Add(10);
            System.Console.WriteLine(list.Get(0));   // 10
            System.Console.WriteLine(list.Get(5));   // 0

            #endregion
            Console.WriteLine("--------------------------");

            #region Q15
            //It lets us use a child type where the parent type is expected. 
            //The out keyword means T is only used as output (returned).
            IProducer<Animal> p = new DogProducer();

            #endregion

            Console.WriteLine("--------------------------");

            #region Q16

            #endregion







        }
    }
}
