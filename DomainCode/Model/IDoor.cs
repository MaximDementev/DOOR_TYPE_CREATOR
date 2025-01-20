using Autodesk.Revit.DB;
using System.Collections.Generic;

namespace DOOR_TYPE_CREATOR
{
    public interface IDoor
    {
        // --------------- Main Properties -----------

        public BuiltInCategory GetBuiltInCategory();
        public void SetFamily(Family family);
        public Family GetFamily();
        public string GetSymbolName();
        public string GetName();
        public Dictionary<string, string> GetSymbolParamsAndValues();

        // --------------- Door Properties -----------

        public void SetLeave1Length(int value);
        public void SetLeave2Length(int value);
        public void SetLeave1Hight(int value);
        public void SetLeave2Hight(int value);
        public void SetTransomHight(int value);
        public void SetDoorsill(bool value);
        public void SetOpensToLeft(bool value);
    }
}
