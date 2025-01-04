using Autodesk.Revit.DB;

namespace DOOR_TYPE_CREATOR
{
    internal static class ObjectFactory
    {
        public static IFamilyHandler GetFamilyHandler(IFamily family)
        {
            switch (family.GetBuiltInCategory())
            {
                case BuiltInCategory.OST_Doors:
                    {
                        return DoorFamilyHandler.Instance;
                    }
                default:
                    {
                        return null;
                    }
            }
        }
    }
}
