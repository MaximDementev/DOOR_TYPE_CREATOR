using System.ComponentModel;

namespace DOOR_TYPE_CREATOR
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum LeaveType
    {
        [Description("Без перекладины_Глухое")]
        NoGlassedNoDivider,
        [Description("Без перекладины_Остекленное")]
        GlassedNoDivider,
        [Description("Глухое / Глухое")]
        NoGlassedAndNoGlassed,
        [Description("Остекленное / Глухое")]
        GlassedAnsNoGlassed,
        [Description("Остекленное / Остекленное")]
        GlassedAndGlassed
    }
}
