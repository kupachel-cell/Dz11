using System.Collections;
namespace Dz11tum
{
    public class BuildingCreator
    {
        private static Hashtable TableOfBuildings= new Hashtable();
        public static uint CreateBuild()
        {
            Building newBuilding = new Building();
            TableOfBuildings.Add(newBuilding.BuildNum, newBuilding);
            return newBuilding.BuildNum;
        }

        public static uint CreateBuild(uint? BuildNum, float Height, byte FloorsQuantity, uint ApartmentsQuantity, byte EntrantsQuantity)
        {
            Building newBuilding = new Building(BuildNum, Height, FloorsQuantity, ApartmentsQuantity, EntrantsQuantity);
            TableOfBuildings.Add(newBuilding.BuildNum, newBuilding);
            return newBuilding.BuildNum;
        }
    }
}
