using System.ComponentModel;

namespace DOOR_TYPE_CREATOR
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum TransomType
    {
        [Description("Без фрамуги")]
        NoTransom,
        [Description("Без обрамления")]
        NoFramed,
        [Description("С обрамлeнием / Разделитель")]
        FramedDivider,
        [Description("С обрамлением")]
        Framed
    }
}
