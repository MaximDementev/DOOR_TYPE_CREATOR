using Autodesk.Revit.DB;
using System;
using System.ComponentModel;

namespace DOOR_TYPE_CREATOR
{
    public class SteelDoor : IDoor
    {

        #region Private Field
        private Config _config;
        private Family _family;
        private DoorType DoorType { get; set; } = DoorType.STEEL;    
        public int _doorFrameLength;
        private string _transomType;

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
        public string TechnicalStandart { get; private set; }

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
        private int _doorLength = 300;

        [Category("4) Основные размеры")]
        [DisplayName("Общая высота проема")]
        [Description("Суммарная высота полотен, фрамуги, толщин рам и монтажных зазоров")]
        [Browsable(true)]
        public int DoorHight { get; private set; } = 300;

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
        private int _frameLength ;

        [Category("4) Основные размеры")]
        [DisplayName("Высота коробки")]
        [Description("Суммарная высота полотен, фрамуги и толщин рам")]
        [Browsable(true)]
        public int FrameHight { get; private set; }

        [Browsable(false)]
        public DoorLeave DoorLeave1 { get; set; } = new DoorLeave
        {
            Length = 300,
            Hight = 300
        };

        [Browsable(false)]
        public DoorLeave DoorLeave2 { get; set; } = new DoorLeave
        {
            Length = 300,
            Hight = 300
        };

        [Category("4) Основные размеры")]
        [DisplayName("Высота фрамуги")]
        [Description("Высота фрамуги между рамой")]
        [Browsable(true)]
        public int TransomHight { get; private set; } = 300;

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
                if (DoorLeave2.Length == 0)
                {
                    if (DoorOpensToLeft)
                        return "Налево";
                    else return "Направо";
                }

                if (DoorLeave1.Length == DoorLeave2.Length)
                    return "";
                if (DoorLeave1.Length > DoorLeave2.Length)
                    return "Налево";
                return "Направо";

            }
            private set;
        }

        [Category("5) Дополнительные данные")]
        [DisplayName("Порог")]
        [Description("Тип данных - да/нет")]
        [TypeConverter(typeof(BoolTypeConverter))]
        public bool Doorsill { get; set; } = false;

        [Category("5) Дополнительные размеры")]
        [DisplayName("Толщина рамы")]
        [Description("Толщина рамы зависит от материала двери")]
        [ReadOnly(true)]
        public int DoorFrameLength
        {
            get
            { return _doorFrameLength; }
            set { _doorFrameLength = value; }
        }

        [Category("5) Дополнительные размеры")]
        [DisplayName("Ширина монтажного зазора")]
        [Description("Ширина вертикального монтажного зазора")]
        public int InstalGapLength { get; private set; } = 30;

        [Category("5) Дополнительные размеры")]
        [DisplayName("Высота монтажного зазора")]
        [Description("Ширина горизонтального монтажного зазора")]
        public int InstalGapHight { get; private set; } = 30;
        #endregion

        #endregion

        #region Constructor
        public SteelDoor (Config config)
        {
            _config = config;
            InitPrivateFields();
        }
        private void InitPrivateFields()
        {
            _doorFrameLength = _config.SteelDoor_DoorFrameLength;
            TechnicalStandart = _config.SteelDoor_TechnicalStandart;
        }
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

            typeName += $"_{_doorLength}";
            if (DoorLeave1.Length != DoorLeave2.Length && DoorLeave2.Length > 0)
            {
                int maxLeaveLength = Math.Max(DoorLeave1.Length, DoorLeave2.Length);
                typeName += $"({ maxLeaveLength})";
            }
            typeName += $"х{DoorHight.ToString()}";
            if (TransomHight != 0) typeName += $"({TransomHight})";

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

            //---------- взломоустойчивость   --------------
            if (BurglarResistant) typeName += "_ВУ";

            //---------- остекленность --------------
            if (GlassedDoor) typeName += "_О";
            else typeName += "_Г";

            // ----------- фрамуга ------------
            if (TransomHight != 0) typeName += "_Ф";


            //---------- открываемость в помещение   --------------
            switch (openingToRoom)
            {
                case OpeningToRoom.In:
                    typeName += "_внП";
                    break;
                case OpeningToRoom.Out:
                    typeName += "_нП";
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
            name = EnumExtensions.GetEnumDescription(SteelDoorPurpose);

            // ----------- количество полотен ------------
            if (DoorLeave2.Length == 0)  name += " Оп";            
            else name += " Дп";
            
            // ----------- порог ------------
            if (Doorsill) name += " Прг"; 
            else name += " Брг";
            //------------ направление открывания -------------
            if ( DoorLeave2.Length == 0)
            {
                if (DoorOpensToLeft)
                name += " Л";
                else name += " Пр";
            }
            else 
            {
                if (DoorLeave1.Length > DoorLeave2.Length) name += " Л";
                if (DoorLeave1.Length < DoorLeave2.Length) name += " Пр";
            }

            //---------- открываемость в помещение --------------
            name += $" {EnumExtensions.GetEnumDescription(openingToRoom)}";

            //---------- конструктивное исполнение --------------
            name += $" {EnumExtensions.GetEnumDescription(DesignExecution)}";

            //---------- размер коробки --------------
            name += $" {FrameHight}х{_frameLength}";

            //---------- , главная створка {max} мм  --------------
            if (DoorLeave1.Length != DoorLeave2.Length && DoorLeave2.Length > 0)
            {
                int max = Math.Max(DoorLeave1.Length, DoorLeave2.Length);
                name += $", главная створка {max} мм";
            }

            //---------- , высота фрамуги {DoorTransomHight} мм   --------------
            if (TransomHight != 0) name += $", высота фрамуги {TransomHight} мм";
            

            //---------- , остекленная   --------------
            if (GlassedDoor)name += ", остекленная";

           

            return name;
        }

        public string GetFireResistance()
        {
            return null;
        }

        public TransomType GetTransomType()
        {
            EnumDescriptionTypeConverter converter = new EnumDescriptionTypeConverter(typeof(TransomType));

            TransomType result = (TransomType)converter.ConvertFrom(null, null, _transomType);

            return result;
        }

        public void SetTransomType(string transomType)
        {
            if (transomType == EnumExtensions.GetEnumDescription(TransomType.NoTransom))
                _transomType = EnumExtensions.GetEnumDescription(TransomType.Framed);
            else _transomType = transomType;
        }

        public LeaveType GetLeaveType()
        {
            if (GlassedDoor) return LeaveType.GlassedNoDivider;
            else return LeaveType.NoGlassedNoDivider;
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
            if (TransomHight > 0)  transom = TransomHight + _doorFrameLength; 

            //------------------ InstalGap ----------------------
            decimal tempDoorLength = 2 * _doorFrameLength + DoorLeave1.Length
                + DoorLeave2.Length + 2 * 20;
            tempDoorLength = Math.Ceiling(tempDoorLength / 50) * 50;

            decimal tempDoorHight = DoorLeave1.Hight + _doorFrameLength + transom + 20;
            tempDoorHight = Math.Ceiling(tempDoorHight / 50) * 50;

            InstalGapLength = (int)(tempDoorLength - (2 * _doorFrameLength + DoorLeave1.Length
                + DoorLeave2.Length)) / 2;
            InstalGapHight = (int)(tempDoorHight - (DoorLeave1.Hight + _doorFrameLength + transom));
            //---------------------------------------------------

            _frameLength = 2 * _doorFrameLength + DoorLeave1.Length + DoorLeave2.Length;
            FrameHight = DoorLeave1.Hight + DoorFrameLength + transom;

            _doorLength = _frameLength + 2 * InstalGapLength;
            DoorHight = FrameHight + InstalGapHight;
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
