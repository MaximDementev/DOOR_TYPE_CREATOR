using System.ComponentModel;

namespace DOOR_TYPE_CREATOR
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum FireResistance_SteelGost
    {
        [Description("EIS15")]
        EIS15,
        [Description("EIS30")]
        EIS30,
        [Description("EIS60")]
        EIS60,
        [Description("EI15")]
        EI15,
        [Description("EI30")]
        EI30,
        [Description("EI60")]
        EI60,
    }
}
