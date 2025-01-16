using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace DOOR_TYPE_CREATOR
{
    public interface IDoor
    {
        Family getFamily();

        public BuiltInCategory GetBuiltInCategory();


        public string GetSymbolName();

        public FamilySymbol GetExistingSymbol();


    }
}
