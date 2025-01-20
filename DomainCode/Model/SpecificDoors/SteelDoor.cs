using Autodesk.Revit.DB;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Linq;


namespace DOOR_TYPE_CREATOR
{
    public class SteelDoor : IDoor
    {

        #region Private Field
        private Family _family;
        private DoorType DoorType { get; set; } = DoorType.STEEL;    
        public static int _doorFrameLength = 30;
        #endregion

        #region Public Field

        #region General Field

        [Category("1) Семейство")]
        [DisplayName("Имя семейства")]
        [Description("Имя семейства")]
        [ReadOnly(false)]
        public string Family_Name { get; private set; }

        [Category("1) Семейство")]
        [DisplayName("Имя типа")]
        [Description("Имя типа составляется по внутренним правилам организации")]
        [ReadOnly(false)]
        public string Symbol_Name 
        { get
            {
                return GetSymbolName();
            }
            private set; 
        }

        [Category("2) Текст")]
        [DisplayName("ADSK_Наименование")]
        [Description("ADSK_Наименование")]
        [ReadOnly(false)]
        public string Name 
        { get
            {
                return GetName();
            }
            private set; 
        }

        [Category("2) Текст")]
        [DisplayName("ADSK_Обозначение")]
        [Description("ГОСТ, ТУ, СТО и др.")]
        public string TechnicalStandart { get; } = "ГОСТ Р 57327-2016";


        //[Category("3) Основные параметры")]
        //[DisplayName("ADSK_Предел огнестойкости")]
        //[Description("ГОСТ, ТУ, СТО и др.")]
        //[Browsable(false)]
        //public FireResistance FireResistance { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Назначение")]
        [Description("ДСН А - дверной стальной блок наружный (группы А)" +
            "\nДСВх Б - дверной стальной блок входной с лестничной клетки (группы Б)" +
            "\nДСВ В - дверной стальной блок внутренний (группы В)" +
            "\nДСВв В1 - дверной стальной блок внутренний для вспомогательных " +
            "помещений (группа В1; чердаков, подвалов, технических этажей, тамбуров)" +
            "\nДСУЗ Г - дверной стальной блок с усиленными защитными функциями (группа Г)")]
        public SteelDoorPurpose SteelDoorPurpose { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Открываемость в помещение")]
        [Description("Вн - открывание внутрь помещения," +
            "\nН - открывание наружу")]
        public OpeningToRoom openingToRoom { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Вариант конструктивного исполнения")]
        [Description("П2лс - с полотнами из двух стальных листов" +
            "\nПкомб - комбинированный" +
            "\nПсп - с дверным полотном типа \"сэндвич\"\n" +
            "О - обычное исполнение")]
        public SteelDesignExecution DesignExecution { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Взломоустойчивость")]
        [TypeConverter(typeof(BoolTypeConverter))]
        public bool BurglarResistant { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Дверь остекленная")]
        [TypeConverter(typeof(BoolTypeConverter))]
        [Browsable(true)]
        public bool GlassedDoor { get; set; }

        #endregion

        #region SIZE
        [Category("4) Основные размеры")]
        [DisplayName("Общая длина проема")]
        [Description("Суммарная длина полотен, толщин рам и монтажных зазоров")]
        public int DoorLength {
            get
            {
                ReCalcSize();
                return _doorLength;
            }
            private set
            {
                _doorLength = value;
            } }
        private int _doorLength;

        [Category("4) Основные размеры")]
        [DisplayName("Общая высота проема")]
        [Description("Суммарная высота полотен, фрамуги, толщин рам и монтажных зазоров")]
        [Browsable(true)]
        public int DoorHight { get; private set; }

        [Category("4) Основные размеры")]
        [DisplayName("Длина коробки")]
        [Description("Суммарная длина полотен и толщин рам")]
        public int FrameLength
        {
            get
            {
                ReCalcSize();
                return _frameLength;
            }
            private set
            {
                _frameLength = value;
            }
        }
        private int _frameLength;

        [Category("4) Основные размеры")]
        [DisplayName("Высота коробки")]
        [Description("Суммарная высота полотен, фрамуги и толщин рам")]
        [Browsable(true)]
        public int FrameHight { get; private set; }

        [Browsable(false)]
        public DoorLeave DoorLeave1 { get; set; } = new DoorLeave();
                
        [Browsable(false)]
        public DoorLeave DoorLeave2 { get; set; } = new DoorLeave();

        [Category("4) Основные размеры")]
        [DisplayName("Высота фрамуги")]
        [Description("Высота фрамуги между рамой")]
        [Browsable(true)]
        public int TransomHight { get; private set; }
                
        [Browsable(false)]
        public bool DoorOpensToLeft { get; set; } = true;

        [Category("5) Дополнительные данные")]
        [DisplayName("Направление открывания")]
        [ReadOnly(true)]
        [TypeConverter(typeof(BoolTypeConverter))]
        public string DoorOpensDirection 
        { 
            get 
            {
                if (DoorOpensToLeft)
                    return "Налево";
                return "Направо";

            }
            private set; 
        } 

        [Category("5) Дополнительные данные")]
        [DisplayName("Порог")]
        [Description("Тип данных - да/нет")]
        [ReadOnly(true)]
        [TypeConverter(typeof(BoolTypeConverter))]
        public bool Doorsill { get; set; } = false;

        [Category("5) Дополнительные размеры")]
        [DisplayName("Толщина рамы")]
        [Description("Толщина рамы зависит от материала двери")]
        public int DoorFrameLength { get; private set; } = _doorFrameLength;

        [Category("5) Дополнительные размеры")]
        [DisplayName("Ширина монтажного зазора")]
        [Description("Ширина вертикального монтажного зазора")]
        public int InstalGapLength { get; private set; }

        [Category("5) Дополнительные размеры")]
        [DisplayName("Высота монтажного зазора")]
        [Description("Ширина горизонтального монтажного зазора")]
        public int InstalGapHight { get; private set; }
        #endregion

        #endregion

        //--------------------- public methods (this) --------------------- 

        #region  Main Properties

        public BuiltInCategory GetBuiltInCategory()
        {
            return BuiltInCategory.OST_Doors;
        }

        public Family GetFamily()
        {
            return _family;
        }

        public void SetFamily(Family family)
        {
            if (family == null)
                return;

            _family = family;
            Family_Name = family.Name;
        }

        public string GetSymbolName()
        {
            string typeName = "";

            //---------- назначение ---------------
            switch (SteelDoorPurpose)
            {
                case SteelDoorPurpose.DSN_A:
                    typeName += "Н";
                    break;
                case SteelDoorPurpose.DSV_B:
                    typeName += "Вх";
                    break;
                case SteelDoorPurpose.DSV_V:
                    typeName += "В";
                    break;
                case SteelDoorPurpose.DSVv_V1:
                    typeName += "Вв";
                    break;
                case SteelDoorPurpose.DSUZ_G:
                    typeName += "УЗ";
                    break;
                default:
                    break;

            }

            //-------- размеры ------------------

            //if (DoorLeave1.Length != DoorLeave2.Length)
            //{
            //    int maxLeaveLength = Math.Max(DoorLeave1.Length, DoorLeave2.Length);
            //    typeName += $"_{DoorLength}({maxLeaveLength})х{DoorHight}({TransomHight})";
            //}
            ////else 
            //typeName += "_" + DoorLength.ToString();
            //typeName += "х" + DoorHight.ToString();

            //------------ направление открывания -------------
            if (DoorLeave2.Length == 0)
            {
                if (DoorOpensToLeft) typeName += "_Л";
                else typeName += "_Пр";
            }
            else
            {
                if (DoorLeave1.Length > DoorLeave2.Length) typeName += "_Л";
                if (DoorLeave1.Length < DoorLeave2.Length) typeName += "_Пр";
            }

            // ----------- порог ------------
            if (Doorsill)  typeName += "_Прг";
            else typeName += "_Бпр";

            //---------- остекленность --------------
            if (GlassedDoor) typeName += "_О";
            else typeName += "_Г";

            return typeName;
        }

        public string GetName()
        {
            string name;

            // ----------- назначение двери ------------
            name = EnumExtensions.GetEnumDescription(SteelDoorPurpose);

            // ----------- количество полотен ------------
            if (DoorLeave2.Length == 0)
            {
                name += "_Оп";
            }
            else
            {
                name += "_Дп";
            }
            // ----------- порог ------------
            if (Doorsill)
            {
                name += "_Прг";
            }
            else
            {
                name += "_Брг";
            }
            //------------ направление открывания -------------
            if ( DoorLeave2.Length == 0)
            {
                if (DoorOpensToLeft)
                name += "_Л";
                else name += "_Пр";
            }
            else 
            {
                if (DoorLeave1.Length > DoorLeave2.Length) name += "_Л";
                if (DoorLeave1.Length < DoorLeave2.Length) name += "_Пр";
            }

            //---------- открываемость в помещение --------------
            name += "_" + EnumExtensions.GetEnumDescription(openingToRoom);

            //---------- конструктивное исполнение --------------
            name += "_" + EnumExtensions.GetEnumDescription(DesignExecution);

            //---------- размер коробки --------------
            name += $"_{FrameHight}х{_frameLength}";

            //---------- _главная створка {max} мм  --------------
            if (DoorLeave2.Length != 0)
            {
                int max = Math.Max(DoorLeave1.Length, DoorLeave2.Length);
                name += $"_главная створка {max} мм ";
            }

            //---------- _высота фрамуги {DoorTransomHight} мм   --------------
            if (TransomHight != 0)
            {
                name += $"_высота фрамуги {TransomHight} мм ";
            }

            //---------- _остекленная   --------------
            if (GlassedDoor)
            {
                name += "_остекленная";
            }

            return name;
        }

        public Dictionary<string, string> GetSymbolParamsAndValues()
        {
            Dictionary<string, string> _paramsAndValuesDict = new Dictionary<string, string>
            {
                {"ADSK_Наименование", Name },
                {"Коробка_Ширина", DoorFrameLength.ToString() },
                {"Полотно Правое_Ширина", DoorLeave2.Length.ToString() },
                {"Полотно Левое_Ширина", DoorLeave1.Length.ToString()  },
                {"Монтажный зазор_Справа и Слева", InstalGapLength.ToString() },
                {"Монтажный зазор_Сверху", InstalGapHight.ToString() },
                {"Фрамуга_Высота", TransomHight.ToString() },
                {"Полотно_Высота", DoorLeave1.Hight.ToString() },
                {"Полотно_Левое", Name },
                {"ADSK_Обозначение", TechnicalStandart.ToString() },
                //{"ADSK_Предел огнестойкости", Name },
                //{"Порог", Doorsill.ToString() },
                //{"Полотно Правое_Тип", Name },
                //{"Полотно Левое_Тип", Name }
            };

            return _paramsAndValuesDict;
        }

        #endregion

        #region   Door Properties

        public void SetTransomHight(int value)
        {
            TransomHight = value;
        }

        public void SetLeave1Length(int value)
        {
            DoorLeave1.Length = value;
        }

        public void SetLeave2Length(int value)
        {
            DoorLeave2.Length = value;
        }

        public void SetLeave1Hight(int value)
        {
            DoorLeave1.Hight = value;
        }

        public void SetLeave2Hight(int value)
        {
            DoorLeave2.Hight = value;
        }

        public void SetDoorsill(bool value)
        {
            Doorsill = value;
        }

        public void SetOpensToLeft(bool value)
        {
            DoorOpensToLeft = value;
        }

        #endregion

        //--------------------- private methods (Size) --------------------- 

        private void ReCalcSize()
        {
            int transom = 0;
            if (TransomHight > 0)
            { transom = TransomHight + DoorFrameLength; }

            //------------------ InstalGap ----------------------
            decimal tempDoorLength = 2 * DoorFrameLength + DoorLeave1.Length
                + DoorLeave2.Length + 2 * 20;
            tempDoorLength = Math.Ceiling(tempDoorLength / 50) * 50;

            decimal tempDoorHight = DoorLeave1.Hight + DoorFrameLength + transom + 20;
            tempDoorHight = Math.Ceiling(tempDoorHight / 50) * 50;

            InstalGapLength = (int)(tempDoorLength - (2 * DoorFrameLength + DoorLeave1.Length
                + DoorLeave2.Length)) / 2;
            InstalGapHight = (int)(tempDoorHight - (DoorLeave1.Hight + DoorFrameLength + transom));
            //---------------------------------------------------

            _frameLength = 2 * DoorFrameLength + DoorLeave1.Length + DoorLeave2.Length;
            FrameHight = DoorLeave1.Hight + DoorFrameLength + transom;

            _doorLength = _frameLength + 2 * InstalGapLength;
            DoorHight = FrameHight + InstalGapHight;

            Symbol_Name = GetSymbolName();
        }

    }


    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum SteelDoorPurpose
    {
        [Description("ДСН А")]
        DSN_A,

        [Description("ДСВх Б")]
        DSV_B,

        [Description("ДСВ В")]
        DSV_V,

        [Description("ДСВв В1")]
        DSVv_V1,

        [Description("ДСУЗ Г")]
        DSUZ_G,
    }

    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum SteelDesignExecution
    {
        [Description("П2лс")]
        P2ls,

        [Description("Пкомб")]
        Pcomb,

        [Description("Псп")]
        Psp,

        [Description("О")]
        Ob
    }

    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum OpeningToRoom
    {
        [Description("Вн")]
        In,

        [Description("Н")]
        Out,
    }
}
