using System;
using System.Collections.Generic;
using System.ComponentModel;

using Autodesk.Revit.DB;

namespace DOOR_TYPE_CREATOR
{
    public class SuperDoor
    {
        #region Private Field
        private Document doc;

        private static Dictionary<DoorType, int> _frameLengthSizeDict = new Dictionary<DoorType, int>
        {
            { DoorType.STEEL, 30 },
            { DoorType.WOOD, 40 },
            { DoorType.ALUMINIUM, 60 },
            { DoorType.PVC, 50 },
        };
        private static Dictionary<DoorType, string> _doorTypeNameDict = new Dictionary<DoorType, string>
        {
            {DoorType.STEEL, "Стальная" },
            {DoorType.WOOD, "Деревянная" },
            {DoorType.ALUMINIUM, "Алюминиевая" },
            {DoorType.PVC, "ПВХ" }
        };
        private static Dictionary<DoorType, string> _doorTypeTechnicalStandartDict = new Dictionary<DoorType, string>
        {
            {DoorType.STEEL, "ГОСТ 31173-2016" },
            {DoorType.WOOD, "ГОСТ 475-2016" },
            {DoorType.ALUMINIUM, "ГОСТ 23747-2015" },
            {DoorType.PVC, "ГОСТ 30970-2023" }
        };


        #endregion

        #region Public Field

        public Family Family;
        public BuiltInCategory _BuiltInCategory = BuiltInCategory.OST_Doors;

        [Category("1) Семейство")]
        [DisplayName("Имя семейства")]
        [Description("Имя семейства")]
        [ReadOnly(false)]
        public string Family_Name { get; set; }

        [Category("1) Семейство")]
        [DisplayName("Имя типа")]
        [Description("Имя типа")]
        [ReadOnly(false)]
        public string TypeName { get; set; }

        [Category("2) Текст")]
        [DisplayName("ADSK_Наименоваание")]
        [Description("ADSK_Наименоваание")]
        [ReadOnly(false)]
        public string Name { get; set; }

        [Category("2) Текст")]
        [DisplayName("ADSK_Обозначение")]
        [Description("ГОСТ, ТУ, СТО и др.")]
        public string TechnicalStandart
        { get 
            {
                string standart = _doorTypeTechnicalStandartDict[_doorType];
                if (FireResistance != FireResistance.none)
                    standart = "ГОСТ Р 57327-2016";
                else return standart;

                if (_doorType == DoorType.ALUMINIUM ||
                FireResistance.ToString().Contains("W") )
                standart = "Индивидуальное изготовление";
                return standart; 
            } 
        }

        [Category("2) Текст")]
        [DisplayName("Описание")]
        [Description("Описание")]
        [ReadOnly(false)]
        public string Definition { get; set; }
                
        public string DoorTypeName
        {
            get { return _doorTypeNameDict[_doorType]; 
            }
            private set;
        }
        private DoorType _doorType;
        [Category("3) Основные параметры")]
        [DisplayName("Тип двери")]
        [Description("Материал двери влияет на его противопожарные свойства, на конструктивные решения и др.")]
        public DoorType DoorType
        {
            get { return _doorType; }
            set { _doorType = value; ReCalcSize(); }
        }

        
        //SIZE
        [Category("4) Основные размеры")]
        [DisplayName("Общая длина проема")]
        [Description("Суммарная длина полотен, толщин рам и монтажных зазоров")]
        public int DoorLength { get; private set; }

        [Category("4) Основные размеры")]
        [DisplayName("Общая высота проема")]
        [Description("Суммарная высота полотен, фрамуги, толщин рам и монтажных зазоров")]
        public int DoorHight { get; private set; }
                
        [Category("5) Дверные полотна и фрамуга")]
        [DisplayName("Левое полотно")]
        [Description("Тип левого полотна")]
        [ReadOnly(false)]
        [TypeConverter(typeof(DoorLeaveConverter))]
        public DoorLeave doorLeave1 { get; set; } = new DoorLeave();

        [Category("5) Дверные полотна и фрамуга")]
        [DisplayName("Правое полотно")]
        [Description("Тип правого полотна")]
        [ReadOnly(false)]
        [TypeConverter(typeof(DoorLeaveConverter))]
        public DoorLeave doorLeave2 { get; set; } = new DoorLeave();

        [Category("5) Дверные полотна и фрамуга")]
        [DisplayName("Высота фрамуги")]
        [Description("Высота фрамуги между рамой")]
        public int DoorTransomHight { get; private set; }

        [Category("6) Дополнительные данные")]
        [DisplayName("Полотно_Левое")]
        [Description("Тип данных - да/нет")]
        [ReadOnly(false)]
        [TypeConverter(typeof(BoolTypeConverter))]
        public bool DoorOpensToLeft { get; set; } = true;

        [Category("6) Дополнительные данные")]
        [DisplayName("Порог")]
        [Description("Тип данных - да/нет")]
        [ReadOnly(false)]
        [TypeConverter(typeof(BoolTypeConverter))]
        public bool Doorsill { get; set; } = false;

        [Category("6) Дополнительные размеры")]
        [DisplayName("Толщина рамы")]
        [Description("Толщина рамы зависит от материала двери")]
        public int DoorFrameLength { get; private set; }

        [Category("6) Дополнительные размеры")]
        [DisplayName("Ширина монтажного зазора")]
        [Description("Ширина вертикального монтажного зазора")]
        public int InstalGapLength { get; private set; }

        [Category("6) Дополнительные размеры")]
        [DisplayName("Высота монтажного зазора")]
        [Description("Ширина горизонтального монтажного зазора")]
        public int InstalGapHight { get; private set; }

        [Category("3) Основные параметры")]
        [DisplayName("ADSK_Предел огнестойкости")]
        [Description("ГОСТ, ТУ, СТО и др.")]
        public FireResistance FireResistance { get; private set; }
        #endregion

        //--------------------- public methods (this) --------------------- 

        public Document GetDocument()
        {
            return doc;
        }

        public void SetDocument(Document doc)
        {
            this.doc = doc;
        }

        public BuiltInCategory GetBuiltInCategory()
        {
            return _BuiltInCategory;
        }

        public Family getFamily()
        {
            return Family;
        }

        public string GetFamilyName()
        {
            //return this.Family_Name;
            return "Имя семейства";
        }

        public void SetFamilyName(string FamilyName)
        {
            this.Family_Name = FamilyName;
        }

        public string GetTypeName()
        {
            //нужно сделать метод, который из
            //параметров объекта формирует имя типа
            //return this.TypeName;
            return "Имя типа семейства";
        }

        public void SetFireResistance (FireResistance Type)
        { this.FireResistance = Type; }

        public void SetDoorTransomHight(int hight)
        {
            DoorTransomHight = hight; 
            ReCalcSize();
        }

        public Dictionary<string, string> GetParametersValues()
        {
            Dictionary<string, string> _doorParametersValuesDict = new Dictionary<string, string>
            {
                { "Коробка_Ширина", DoorFrameLength.ToString()},
                { "Полотно Правое_Тип", doorLeave1.FamilyName},
                { "Полотно Левое_Тип", doorLeave2.FamilyName},
                { "Полотно Правое_Ширина", doorLeave1.Length.ToString()},
                { "Полотно Левое_Ширина", doorLeave2.Length.ToString()},
                { "Монтажный зазор_Справа и Слева",InstalGapLength.ToString()},
                { "Монтажный зазор_Сверху", InstalGapHight.ToString()},
                { "Фрамуга_Высота",DoorTransomHight.ToString()},
                { "Порог", Doorsill.ToString()},
                //{ "##Открывание",},
                //{ "Описание",},
                { "ADSK_Обозначение", TechnicalStandart},
                { "ADSK_Предел огнестойкости",this.FireResistance.ToString()}
            };

            foreach (var key in _doorParametersValuesDict.Keys)
            {
                if (string.IsNullOrEmpty(_doorParametersValuesDict[key]))
                    _doorParametersValuesDict.Remove(key);
            }

            return _doorParametersValuesDict;
        }

        //--------------------- public methods (Size) --------------------- 

        public IDoor GetSpecificDoor()
        {
            switch (_doorType)
            {
                case DoorType.STEEL:
                    {
                        SteelDoor door = new SteelDoor();
                        //заполнение полей
                        return door;
                    }
                case DoorType.WOOD:
                    {
                        SteelDoor door = new SteelDoor();
                        //заполнение полей
                        return door;
                    }
                default:
                    {
                        return null;
                    }
            }
        }

        //--------------------- private methods (Size) --------------------- 
        private void ReCalcSize() 
        {
            DoorFrameLength = _frameLengthSizeDict[_doorType];

            int transom = 0;
            if (DoorTransomHight > 0)
            { transom = DoorTransomHight + DoorFrameLength; }

            //------------------ InstalGap ----------------------
            decimal tempDoorLength = 2 * DoorFrameLength + doorLeave1.Length 
                + doorLeave2.Length + 2 * 20;
            tempDoorLength = Math.Ceiling(tempDoorLength / 50)*50;

            decimal tempDoorHight = doorLeave1.Hight + DoorFrameLength + transom + 20;
            tempDoorHight = Math.Ceiling(tempDoorHight / 50) * 50;

            InstalGapLength = (int)(tempDoorLength - (2 * DoorFrameLength + doorLeave1.Length
                + doorLeave2.Length))/2;
            InstalGapHight = (int)(tempDoorHight - (doorLeave1.Hight + DoorFrameLength + transom));
            //---------------------------------------------------


            DoorLength = 2 * DoorFrameLength + doorLeave1.Length + doorLeave2.Length + 2 * InstalGapLength;
            DoorHight = doorLeave1.Hight + DoorFrameLength + transom + InstalGapHight;
        }
        
    }
}
