using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DOOR_TYPE_CREATOR
{
    public static class FamilyParamHandler
    {
        public static Dictionary<string, string> GetParamsAndValuesForOneLieveDoor(IDoor door)
        {

            //набор параметров для однопольной двери
            Dictionary<string, string> _paramsAndValuesDict = new Dictionary<string, string>
            {
                //типы вложенных семейств
                //{"Фрамуга_Тип", *** },
                //{"Полотно_Тип", ### },

                //текст
                {"ADSK_Наименование", door.GetName() },
                {"ADSK_Обозначение", door.TechnicalStandart },

                {"Порог", door.Doorsill.ToString() },
                //{"Полтно_Левое", *** },

                //размеры фрамуга
                {"Фрамуга_Высота", door.TransomHight.ToString() },
                //{"Фрамуга_Рама_Высота", ***},
                //{"Фрамуга_Рама_Ширина", ***},

                //размеры полотна
                {"Полотно_Высота", door.DoorLeave1.Hight.ToString() },
                //{"Полотно_Толщина", **** },
                {"Полотно_Ширина", door.DoorLeave1.Length.ToString()  },

                //размеры монтажные зазоры
                {"Монтажный зазор_Сверху", door.InstalGapHight.ToString() },
                {"Монтажный зазор_Справа и Слева", door.InstalGapLength.ToString() },

                // размеры коробка
                {"Коробка_Ширина",  door.DoorFrameLength.ToString() },
                //{"Коробка_Толщина", **** },

                //размеры рамы

                //огнестойкость
                {"ADSK_Предел огнестойкости", door.GetFireResistance() }
            };
            
            return _paramsAndValuesDict;
        }

        public static Dictionary<string, string> GetSymbolParamsAndValues(IDoor door)
        {
            //набор параметров для двупольной двери
            Dictionary<string, string> _paramsAndValuesDict = new Dictionary<string, string>
            {
                ////типы вложенных семейств
                //{"Фрамуга_Тип", ### },
                //{"Полотно Левое_Тип", ### },
                //{"Полотно Правое_Тип", ### },

                ////текст
                //{"ADSK_Наименование", Name },
                //{"ADSK_Обозначение", TechnicalStandart.ToString() },

                //{"Порог", Doorsill.ToString() },
                ////размеры фрамуга
                //{"Фрамуга_Высота", TransomHight.ToString() },
                //{"Фрамуга_Рама_Высота", ***},
                //{"Фрамуга_Рама_Ширина", ***},
                ////размеры полотна
                //{"Полотно_Высота", DoorLeave1.Hight.ToString() },
                //{"Полотно_Толщина", **** },
                //{"Полотно Правое_Ширина", DoorLeave2.Length.ToString() },
                //{"Полотно Левое_Ширина", DoorLeave1.Length.ToString()  },

                ////размеры монтажные зазоры
                //{"Монтажный зазор_Сверху", InstalGapHight.ToString() },
                //{"Монтажный зазор_Справа и Слева", InstalGapLength.ToString() },

                //// размеры коробка
                //{"Коробка_Ширина", DoorFrameLength.ToString() },
                //{"Коробка_Толщина", **** },

                ////размеры рамы

                ////огнестойкость
                //{"ADSK_Предел огнестойкости", Name }
            };

            return _paramsAndValuesDict;
        }

    }
}
