using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DOOR_TYPE_CREATOR
{
    internal interface IFamilyHandler
    {
        void NewType(IFamily family);

        void SetParametersValues (IFamily family);


    }
}
