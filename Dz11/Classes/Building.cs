namespace Dz11tum
{
    public class Building
    {
        private static uint _buildCount = 1;
 
        public uint BuildNum { get; private set; }
        public float Height { get; set; }
        public byte FloorsQuantity { get; set; }
        public uint ApartmentsQuantity { get; set; }
        public byte EntrantsQuantity { get; set; }



        internal Building()
        {
            BuildNum = GetAutoNumber();
        }

        internal Building(uint? buildNum, float height, byte floorsQuantity, uint apartmentsQuantity, byte entrantsQuantity)
        {
            BuildNum = buildNum ?? GetAutoNumber();
            Height = height;
            FloorsQuantity = floorsQuantity;
            ApartmentsQuantity = apartmentsQuantity;
            EntrantsQuantity = entrantsQuantity;
        }

        private static uint GetAutoNumber()
        {
            _buildCount++;
            return _buildCount;
        }

        public void PrintOnConsole()
        {
            Console.WriteLine($"Номер здания - {BuildNum}\nВысота - {Height}\nКоличество этажей - {FloorsQuantity}\nКоличество квартир - {ApartmentsQuantity}\nКоличество подъездов - {EntrantsQuantity}");
        }

        public double FloorHeight()
        {
            return (Height / FloorsQuantity);
        }

        public uint apartmentsInEntrants()
        {
            return (ApartmentsQuantity / EntrantsQuantity);
        }

        public byte apartmentsInFloors()
        {
            return (byte)(ApartmentsQuantity / FloorsQuantity);
        }
    }
}