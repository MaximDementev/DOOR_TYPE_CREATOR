using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace DOOR_TYPE_CREATOR
{
    public interface IFamily
    {
        Document GetDocument();

        Family getFamily();

        void SetDocument(Document doc);

        BuiltInCategory GetBuiltInCategory();

        string GetFamilyName();

        void SetFamilyName(string FamilyName);

        string GetTypeName();

        Dictionary<string, string> GetParametersValues ();
    }
}
