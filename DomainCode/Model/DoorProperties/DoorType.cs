using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DOOR_TYPE_CREATOR
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum DoorType
    {
        [Description("Стальная")]
        STEEL,

        [Description("Деревянная")]
        WOOD,

        [Description("Алюминиевая")]
        ALUMINIUM,

        [Description("ПВХ")]
        PVC
    }


    public class EnumDescriptionTypeConverter : EnumConverter
    {
        public EnumDescriptionTypeConverter(Type type) : base(type) { }

        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string))
            {
                if (value != null)
                {
                    var field = value.GetType().GetField(value.ToString());
                    var descriptionAttribute = field?.GetCustomAttribute<DescriptionAttribute>();

                    return descriptionAttribute != null ? descriptionAttribute.Description : value.ToString();
                }
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value)
        {
            if (value is string stringValue)
            {
                foreach (var field in EnumType.GetFields())
                {
                    var descriptionAttribute = field.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null && descriptionAttribute.Description == stringValue)
                    {
                        return Enum.Parse(EnumType, field.Name);
                    }
                }
                return Enum.Parse(EnumType, stringValue);
            }
            return base.ConvertFrom(context, culture, value);
        }

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            var values = Enum.GetValues(EnumType);
            return new StandardValuesCollection(values);
        }
    }

    internal static class DoorSubType
    {
        private static List<string> SubTypesSTEEL = new List<string>
        { 
            "глухая внутренняя",
            "глухая внутренняя для вспомогательных помещений",
            "глухая входная",
            "глухая наружная",
            "глухая противопожарная",
            "глухая усиленная",
            "остекленная внутренняя",
            "остекленная внутренняя для вспомогательных помещений",
            "остекленная входная",
            "остекленная наружная",
            "остекленная противопожарная",
            "остекленная усиленная" 
        };

        private static List<string> SubTypesWOOD = new List<string>
        {
            "глухая внутренняя",
            "глухая межкомнатная",
            "глухая наружная",
            "остекленная внутренняя",
            "остекленная межкомнатная",
            "остекленная наружная"
        };

        private static List<string> SubTypesALUMINIUM = new List<string>
        {
            "глухая наружная",
            "глухая противопожарная",
            "комбинированная внутренняя",
            "комбинированная наружная",
            "остекленная внутренняя",
            "остекленная наружная",
            "остекленная противопожарная"
        };

        private static List<string> SubTypesPVC = new List<string>
        {
            "глухая внутренняя",
            "глухая межкомнатная",
            "глухая наружная",
            "комбинированная внутренняя",
            "комбинированная межкомнатная",
            "комбинированная наружная",
            "остекленная внутренняя",
            "остекленная межкомнатная",
            "остекленная наружная"
        };

        internal static List<string> GetDoorSubTypes(DoorType doorType)
        {
            switch (doorType)
            {
                case DoorType.STEEL:
                    { return SubTypesSTEEL; }
                case DoorType.WOOD:
                    { return SubTypesWOOD; }
                case DoorType.ALUMINIUM:
                    { return SubTypesALUMINIUM; }
                case DoorType.PVC:
                    { return SubTypesPVC; }
                    default: return null;
            }
        }

        internal static DoorLeaveType GetDoorLeaveTypeByDefinition(string definition)
        {
            if (definition.Contains("остекленная"))
            { return DoorLeaveType.GLASED_GLASED; }

            if (definition.Contains("комбинированная"))
            { return DoorLeaveType.GLASSED_CLOSED; }

            else
            { return DoorLeaveType.CLOSED_CLOSED; }
        }
    }

}
