using Dz11tum;

namespace Dz11Tum.Classes
{
    [DeveloperInfo("Иван Иванов", "СтройПроект")]
    public class BuildingCollection
    {
        private Building[] _buildings;
        private int _count = 0;

        public uint SizeOfCollection
        {
            get
            {
                return (uint)_buildings.Length;
            }
        }

        public BuildingCollection(uint size = 10)
        {
            _buildings = new Building[size];
        }

        public void Add(Building building)
        {
            if (_count >= _buildings.Length)
            {
                throw new InvalidOperationException($"Массив зданий заполнен (максимум {_buildings.Length}).");
            }
            _buildings[_count++] = building;
        }

        public Building this[uint buildNum]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_buildings[i] != null && _buildings[i].BuildNum == buildNum)
                    {
                        return _buildings[i];
                    }
                }
                throw new KeyNotFoundException($"Здание с номером {buildNum} не найдено.");
            }
        }
    }
}