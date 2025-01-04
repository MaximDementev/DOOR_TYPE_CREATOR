using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace DOOR_TYPE_CREATOR
{
    internal interface IFamily
    {
        Document GetDocument();

        void SetDocument(Document doc);

        BuiltInCategory GetBuiltInCategory();

        string GetFamilyName();

        void SetFamilyName(string FamilyName);

        string GetTypeName();

        Dictionary<string, string> GetParametersValues ();
    }
}
