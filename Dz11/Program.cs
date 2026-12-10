using Dz11tum;
using Dz11Tum.Classes;

namespace Dz11
{
    internal class Program
    {
        public static void Ex2()
        {
            BuildingCollection collection = new BuildingCollection(3);

            Building b1 = new Building(101, 30f, 10, 80, 2);
            Building b2 = new Building(102, 45f, 15, 120, 3);
            Building b3 = new Building(103, 60f, 20, 160, 4);

            collection.Add(b1);
            collection.Add(b2);
            collection.Add(b3);

            Console.WriteLine(collection.SizeOfCollection);
            collection[101u].PrintOnConsole();
            collection[103u].PrintOnConsole();

            Type type = typeof(BuildingCollection);
            DeveloperInfoAttribute? attr = (DeveloperInfoAttribute?)Attribute.GetCustomAttribute(type, typeof(DeveloperInfoAttribute));

            if (attr != null)
            {
                Console.WriteLine(attr.DeveloperName);
                Console.WriteLine(attr.Organization);
            }
        }
        static void Main(string[] args)
        {
            Ex2();
        }
    }
}
