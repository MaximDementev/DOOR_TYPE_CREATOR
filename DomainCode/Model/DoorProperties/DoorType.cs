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
        ALUM,

        [Description("ПВХ")]
        PVC,

        [Description("Стальные противопожарные по ГОСТ Р 57327-2016")]
        STEEL_FR_GOST,

        [Description("Стальные противопожарные индивидуального изготовления")]
        STEEL_FR_INDIVIDUAL,

        [Description("Алюминиевые противопожарные индивидуального изготовления")]
        ALUM_FR_INDIVIDUAL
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

}
