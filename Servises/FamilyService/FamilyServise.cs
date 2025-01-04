using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DOOR_TYPE_CREATOR
{
    internal class FamilyServise : IFamilyService
    {
        public void MakeNewType(IFamily family)
        {
            ObjectFactory.GetFamilyHandler(family).NewType(family);
        }

        public void SetParametersValues (IFamily family)
        {
            ObjectFactory.GetFamilyHandler(family).SetParametersValues(family);
        }
    }
}
