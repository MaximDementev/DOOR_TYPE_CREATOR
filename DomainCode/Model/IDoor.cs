using Autodesk.Revit.DB;

namespace DOOR_TYPE_CREATOR
{
    public interface IDoor
    {
        public void IDoor(Config config);

        #region Fields
        public string TechnicalStandart { get; }
        public int TransomHight { get; }
        public bool DoorOpensToLeft { get; set; }
        public bool Doorsill { get; set; }
        public int DoorFrameLength { get;  }
        public DoorLeave DoorLeave1 { get; set; }
        public DoorLeave DoorLeave2 { get; set; }
        public int InstalGapLength { get; }
        public int InstalGapHight { get;}
        #endregion

        // --------------- Main Properties -----------

        public BuiltInCategory GetBuiltInCategory();
        public void SetFamily(Family family);
        public Family GetFamily();
        public string GetSymbolName();
        public string GetName();
        public string GetFireResistance();
        public TransomType GetTransomType();
        public LeaveType GetLeaveType();


        // --------------- Door Properties -----------

        public void SetLeave1Length(int value);
        public void SetLeave2Length(int value);
        public void SetLeave1Hight(int value);
        public void SetLeave2Hight(int value);
        public void SetTransomHight(int value);
        public void SetDoorsill(bool value);
        public void SetOpensToLeft(bool value);
        public void SetTransomType(string transomType);

    }
}
