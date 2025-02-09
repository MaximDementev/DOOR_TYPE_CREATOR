using System.Collections.Generic;

namespace DOOR_TYPE_CREATOR
{
    public static class FamilyParamHandler
    {
        public static Dictionary<string, string> GetParamsNamesAndValuesDict(IDoor door)
        {
            Dictionary<string, string> _resultDict; 
            if (door.DoorLeave2?.Length == 0) _resultDict = ForOneLieveDoor(door);
            else _resultDict = ForTwoLieveDoor(door);

            return _resultDict;
        }

        //---------------------------------------------------------------

        private static Dictionary<string, string> ForOneLieveDoor(IDoor door)
        {
            //набор параметров для однопольной двери
            Dictionary<string, string> _resultDict = new Dictionary<string, string>
            {
                //типы вложенных семейств
                {"Полотно_Тип", EnumExtensions.GetEnumDescription(door.GetLeaveType()) },

                {"Полотно_Левое", door.DoorOpensToLeft.ToString() },

                //размеры полотна
                {"Полотно_Ширина", door.DoorLeave1.Length.ToString()  },
            };

            foreach (var item in GeneralParams(door))
            {
                _resultDict.Add(item.Key, item.Value);
            }
            
            return _resultDict;
        }

        private static Dictionary<string, string> ForTwoLieveDoor(IDoor door)
        {
            Dictionary<string, string> _resultDict = new Dictionary<string, string>
            {
                //типы вложенных семейств
                {"Полотно Левое_Тип", EnumExtensions.GetEnumDescription(door.GetLeaveType()) },
                {"Полотно Правое_Тип", EnumExtensions.GetEnumDescription(door.GetLeaveType()) },

                //размеры полотна
                {"Полотно Правое_Ширина", door.DoorLeave2.Length.ToString() },
                {"Полотно Левое_Ширина", door.DoorLeave1.Length.ToString()  },

            };
            foreach (var item in GeneralParams(door))
            {
                _resultDict.Add(item.Key, item.Value);
            }

            return _resultDict;
        }

        private static Dictionary<string, string> GeneralParams(IDoor door)
        {


            Dictionary<string, string> _paramsAndValuesDict = new Dictionary<string, string>
            {
                //типы вложенных семейств
                {"Фрамуга_Тип", EnumExtensions.GetEnumDescription(door.GetTransomType()) },

                //текст
                {"ADSK_Наименование", door.GetName() },
                {"ADSK_Обозначение", door.TechnicalStandart },

                {"Порог", door.Doorsill.ToString() },

                //размеры фрамуга
                {"Фрамуга_Высота", door.TransomHight.ToString() },
                {"Фрамуга_Рама_Высота", door.DoorFrameLength.ToString()},
                {"Фрамуга_Рама_Толщина", door.DoorFrameLength.ToString()},

                //размеры полотна
                {"Полотно_Высота", door.DoorLeave1.Hight.ToString() },
                //{"Полотно_Толщина", **** },

                //размеры монтажные зазоры
                {"Монтажный зазор_Сверху", door.InstalGapHight.ToString() },
                {"Монтажный зазор_Справа и Слева", door.InstalGapLength.ToString() },

                // размеры коробка
                {"Коробка_Ширина",  door.DoorFrameLength.ToString() },
                {"Коробка_Толщина", door.DoorFrameLength.ToString() },

                //размеры рамы

                //огнестойкость
                {"ADSK_Предел огнестойкости", door.GetFireResistance() }
            };

            return _paramsAndValuesDict;
        }

    }
}
