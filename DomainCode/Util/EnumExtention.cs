using System;
using System.ComponentModel;
using System.Reflection;

namespace DOOR_TYPE_CREATOR
{
    public static class EnumExtensions
    {
        public static string GetEnumDescription(Enum value)
        {
            Type enumType = value.GetType();

            MemberInfo[] memberInfo = enumType.GetMember(value.ToString());

            if (memberInfo != null && memberInfo.Length > 0)
            {
                var attrs = memberInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attrs != null && attrs.Length > 0)
                {
                    return ((DescriptionAttribute)attrs[0]).Description;
                }
            }

            return value.ToString();
        }
    }
}



