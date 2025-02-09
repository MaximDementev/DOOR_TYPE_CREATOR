using System.ComponentModel;

namespace DOOR_TYPE_CREATOR
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum FireResistance_Alum
    {    
        [Description("EIS(W)15")]
        EISW15,
        [Description("EIS(W)30")]
        EISW30,
        [Description("EIS(W)60")]
        EISW60,
        [Description("EI(W)15")]
        EIW15,
        [Description("EI(W)30")]
        EIW30,
        [Description("EI(W)60")]
        EIW60,
    }
}
