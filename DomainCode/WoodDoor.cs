using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOOR_TYPE_CREATOR
{
    internal class WoodDoor : IDoor
    {
        public BuiltInCategory GetBuiltInCategory()
        {
            throw new NotImplementedException();
        }

        public FamilySymbol GetExistingSymbol()
        {
            throw new NotImplementedException();
        }

        public Family getFamily()
        {
            throw new NotImplementedException();
        }

        public string GetFamilyName()
        {
            throw new NotImplementedException();
        }

        public Dictionary<string, string> GetParametersValues()
        {
            throw new NotImplementedException();
        }

        public string GetSymbolName()
        {
            throw new NotImplementedException();
        }

        public void SetFamilyName(string FamilyName)
        {
            throw new NotImplementedException();
        }
    }
}
