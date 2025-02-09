using System.ComponentModel;

namespace DOOR_TYPE_CREATOR
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum FireResistance_SteelIndividual
    {
        [Description("EISW15")]
        EIS15,
        [Description("EISW30")]
        EIS30,
        [Description("EISW60")]
        EIS60,
        [Description("EIW15")]
        EI15,
        [Description("EIW30")]
        EI30,
        [Description("EIW60")]
        EI60,
    }
}
