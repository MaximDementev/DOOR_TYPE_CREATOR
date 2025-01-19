using System;
using System.ComponentModel;
using System.Globalization;


namespace DOOR_TYPE_CREATOR
{
    public class BoolTypeConverter : TypeConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            if (destinationType == typeof(string))
                return true;

            return base.CanConvertTo(context, destinationType);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string) && value is bool)
            {
                return (bool)value ? "Да" : "Нет"; // Локализованное текстовое представление
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }

        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (sourceType == typeof(string))
                return true;

            return base.CanConvertFrom(context, sourceType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is string strValue)
            {
                // Преобразование локализованной строки в bool
                if (strValue.Equals("Да", StringComparison.OrdinalIgnoreCase))
                    return true;
                if (strValue.Equals("Нет", StringComparison.OrdinalIgnoreCase))
                    return false;

                throw new FormatException($"Невозможно преобразовать '{strValue}' в логическое значение.");
            }

            return base.ConvertFrom(context, culture, value);
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            // Указываем, что есть стандартные значения для выпадающего списка
            return true;
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            // Указываем, что только стандартные значения допустимы (выпадающий список)
            return true;
        }

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            // Возвращаем стандартные значения для выпадающего списка
            return new StandardValuesCollection(new[] { "Да", "Нет" });
        }
    }
}
