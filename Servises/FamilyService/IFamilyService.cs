using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace DOOR_TYPE_CREATOR
{
    internal interface IFamilyService
    {
        void MakeNewType(IFamily family);

        void SetParametersValues (IFamily family);
    }
}
