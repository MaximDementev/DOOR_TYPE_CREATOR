using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                return (bool)value ? "Да" : "Нет"; // Пример текстового отображения
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
       

    public class DoorLeaveConverter : ExpandableObjectConverter
    {
        // Проверка, можем ли мы преобразовать тип
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            // Если нужно преобразовать в строку, возвращаем true
            if (destinationType == typeof(string))
                return true;

            return base.CanConvertTo(context, destinationType);
        }

        // Преобразование объекта в строку
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string) && value is DoorLeave doorLeave)
            {
                // Возвращаем значение свойства Name
                return doorLeave.Name; // Это свойство в классе DoorLeave
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }
    }

}
