using System.Collections.Generic;
using System.ComponentModel;

namespace DOOR_TYPE_CREATOR

{
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class DoorLeave
    {
        [Category("Дверные полотна и фрамуга")]
        [DisplayName("Длина полотна")]
        [Description("Длина полотна")]
        [ReadOnly(true)]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public int Length { get; set; }
        [Category("Дверные полотна и фрамуга")]
        [DisplayName("Высота полотна")]
        [Description("Высота полотна")]
        [ReadOnly(true)]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public int Hight { get; set; }

        internal string Name 
        {
            get 
            { 
                string name = _doorLeaveNameDict[DoorLeaveType];
                if (Length == 0)
                    name = "Без полотна";
                return name;
            }           
        }

        internal string FamilyName
        {
            get { return _doorLeaveFamilyNameDict[DoorLeaveType]; }
        }


        private DoorLeaveType _doorLeaveType;        
        internal DoorLeaveType DoorLeaveType 
        {
            get { 
                if (Length < 300) 
                { return DoorLeaveType.WITHOUTCROSSBAR_CLOSED; }
                else
                { return _doorLeaveType; } }
            set { _doorLeaveType = value; }
        }

        private static Dictionary<DoorLeaveType, string> _doorLeaveNameDict = new Dictionary<DoorLeaveType, string>
        {
            { DoorLeaveType.WITHOUTCROSSBAR_CLOSED,"Без перекладины_Глухое"},
            { DoorLeaveType.WITHOUTCROSSBAR_GLASSED,"Без перекладины_Остекленное"},
            { DoorLeaveType.CLOSED_CLOSED,"Глухое / Глухое"},
            { DoorLeaveType.GLASSED_CLOSED,"Остекленное / Глухое"},
            { DoorLeaveType.GLASED_GLASED,"Остекленное / Остекленное"}
        };
        private static Dictionary<DoorLeaveType, string> _doorLeaveFamilyNameDict = new Dictionary<DoorLeaveType, string>
        {
            { DoorLeaveType.WITHOUTCROSSBAR_CLOSED,"KRGP_Полотно : Без перекладины_Глухое"},
            { DoorLeaveType.WITHOUTCROSSBAR_GLASSED,"KRGP_Полотно : Без перекладины_Остекленное"},
            { DoorLeaveType.CLOSED_CLOSED,"KRGP_Полотно : Глухое / Глухое"},
            { DoorLeaveType.GLASSED_CLOSED,"KRGP_Полотно : Остекленное / Глухое"},
            { DoorLeaveType.GLASED_GLASED,"KRGP_Полотно : Остекленное / Остекленное"}
        };
    }

    public enum DoorLeaveType
    {
        WITHOUTCROSSBAR_CLOSED, WITHOUTCROSSBAR_GLASSED, CLOSED_CLOSED, GLASSED_CLOSED, GLASED_GLASED
    }
}
