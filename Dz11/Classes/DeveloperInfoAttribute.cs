
namespace Dz11Tum.Classes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string? Organization { get; }
        public string? DevelopmentDate { get; set; }

        public DeveloperInfoAttribute(string developerName)
        {
            DeveloperName = developerName;
        }
        public DeveloperInfoAttribute(string developerName, string info, bool isDate = false)
        {
            DeveloperName = developerName;
            if (isDate)
            {
                DevelopmentDate = info;
            }
            else
            {
                Organization = info;
            }
        }
    }
}