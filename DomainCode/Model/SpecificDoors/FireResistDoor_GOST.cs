using Autodesk.Revit.DB;

using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace DOOR_TYPE_CREATOR
{
    public class FireResistDoor_GOST : IDoor
    {
        #region Private Field
        private Family _family;
        private DoorType DoorType { get; set; } = DoorType.STEEL;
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
        {
            get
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
        {
            get
            {
                return GetName();
            }
            private set;
        }

        [Category("2) Текст")]
        [DisplayName("ADSK_Обозначение")]
        [Description("ГОСТ, ТУ, СТО и др.")]
        public string TechnicalStandart { get; } = "ГОСТ Р 57327-2016";


        [Category("3) Основные параметры")]
        [DisplayName("ADSK_Предел огнестойкости")]
        [Description("ГОСТ, ТУ, СТО и др.")]
        public FireResistance_GOST FireResistance { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Назначение")]
        [Description("ДПС - дверь противопожарная стальная глухая\n" +
            "ДПСО - дверь противопожарная стальная остекленная")]
        public FireResistDoorPurpose FireResistDoorPurpose { get; set; }

        #endregion

        #region SIZE
        [Category("4) Основные размеры")]
        [DisplayName("Общая длина проема")]
        [Description("Суммарная длина полотен, толщин рам и монтажных зазоров")]
        public int DoorLength
        {
            get
            {
                ReCalcSize();
                return _doorLength;
            }
            private set
            {
                _doorLength = value;
            }
        }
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
        public int DoorTransomHight { get; private set; }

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
        public int DoorFrameLength { get; private set; }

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
                if (DoorOpensToLeft)
                    typeName += "_Л";
                else typeName += "_Пр";
            }
            else
            {
                if (DoorLeave1.Length > DoorLeave2.Length) typeName += "_Л";
                if (DoorLeave1.Length < DoorLeave2.Length) typeName += "_Пр";
            }

            //------------ огнестойкость ----------------------
            typeName += $"_{EnumExtensions.GetEnumDescription(FireResistance)}";

            // ----------- порог ------------
            if (Doorsill)
            {
                typeName += "_Прг";
            }
            else
            {
                typeName += "_Бпр";
            }

            //---------- остекленность --------------
            switch (FireResistDoorPurpose)
            {
                case FireResistDoorPurpose.DPS:
                    typeName += "Г";
                    break;
                case FireResistDoorPurpose.DPSO:
                    typeName += "О";
                    break;
                default:
                    break;

            }


            return typeName;
        }

        public string GetName()
        {
            string name;

            // ----------- назначение двери ------------
            name = EnumExtensions.GetEnumDescription(FireResistDoorPurpose);

            // ----------- количество полотен ------------
            if (DoorLeave2.Length == 0)
            {
                name += "_01";
            }
            else
            {
                name += "_02";
            }

            //------------ направление открывания -------------
            if (DoorLeave2.Length == 0)
            {
                if (DoorOpensToLeft)
                    name += "_л.";
                else name += "_пр.";
            }
            else
            {
                if (DoorLeave1.Length > DoorLeave2.Length) name += "_л.";
                if (DoorLeave1.Length < DoorLeave2.Length) name += "_пр.";
            }

            // ----------- предел огнестойкости ------------
            name += $"_{EnumExtensions.GetEnumDescription(FireResistance)}";

            //---------- размер коробки --------------
            name += $"_{FrameHight}-{_frameLength}";

            //----------------- обозначение ТУ --------------
            name += $"_{TechnicalStandart}";

            //---------- _главная створка {max} мм  --------------
            if (DoorLeave2.Length != 0)
            {
                int max = Math.Max(DoorLeave1.Length, DoorLeave2.Length);
                name += $"_главная створка {max} мм ";
            }

            //---------- _высота фрамуги {DoorTransomHight} мм   --------------
            if (DoorTransomHight != 0)
            {
                name += $"_высота фрамуги {DoorTransomHight} мм ";
            }



            return name;
        }

        public Dictionary<string, string> GetSymbolParamsAndValues()
        {
            Dictionary<string, string> _paramsAndValuesDict = new Dictionary<string, string>
            {
                {"ADSK_Марка", "новая марка" },
                {"ADSK_Обозначение", "новое обозначение" },
                {"ADSK_Масса", "50" },

            };

            return _paramsAndValuesDict;
        }

        #endregion

        #region   Door Properties

        public void SetTransomHight(int value)
        {
            DoorTransomHight = value;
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
            DoorFrameLength = 30;

            int transom = 0;
            if (DoorTransomHight > 0)
            { transom = DoorTransomHight + DoorFrameLength; }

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
    public enum FireResistDoorPurpose
    {
        [Description("ДПС")]
        DPS,

        [Description("ДПСО")]
        DPSO
    }

    public enum FireResistance_GOST
    {
        EI15, 
        EIS15, 
        EI30, 
        EI60, 
        EIS60, 
        EIS30, 
    }
}
