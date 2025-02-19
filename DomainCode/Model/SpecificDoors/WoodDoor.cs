using Autodesk.Revit.DB;
using System;
using System.ComponentModel;


namespace DOOR_TYPE_CREATOR
{
    public class WoodDoor : IDoor
    {
        #region Private Field
        private Config _config;
        private Family _family;
        private DoorType DoorType { get; set; } = DoorType.WOOD;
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
        public string TechnicalStandart { get; private set; }

        [Category("3) Основные параметры")]
        [DisplayName("Назначение")]
        [Description("ДН - дверной блок наружный входной в здание" +
            "\nДВ - дверной блок внутренний входной в кватиры и в помещения " +
            "общественных, производственных зданий и cооружений" +
            "\nДМ - дверной блок межкомнатный" +
            "\nДС - дверной блок санузлов")]
        public WoodDoorPurpose WoodDoorPurpose { get; set; }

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
        public int DoorHight { get; private set; }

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

        [Browsable(false)]
        public bool Doorsill
        {
            get
            {
                if (DoorsillType == DoorsillType.WthD)
                    return false;
                return true;
            }
            set;
        }

        [Category("5) Дополнительные данные")]
        [DisplayName("Порог опускающийся")]
        [Description("Опускающийся дверной порог " +
            "(„падающий порог”)\n– оптимальное решение для случаев, когда установка " +
            "обычного порога невозможна по техническим причинам или для учреждений в " +
            "которых необходимо обеспечить беспрепятственное передвижение инвалидным, " +
            "детским колясками и другому транспорту (например, больницы, медицинские и др.")]
        [Browsable(true)]
        public DoorsillType DoorsillType { get; set; }

        [Category("5) Дополнительные размеры")]
        [DisplayName("Толщина рамы")]
        [Description("Толщина рамы зависит от материала двери")]
        [ReadOnly(true)]
        public int DoorFrameLength { get
            { return _doorFrameLength; } set { _doorFrameLength = value; } }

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

        #region Constructor
        public WoodDoor(Config config)
        {
            _config = config;
            InitPrivateFields();
        }
        private void InitPrivateFields() 
        {
            _doorFrameLength = _config.WoodDoor_DoorFrameLength;
            TechnicalStandart = _config.WoodDoor_TechnicalStandart;
        }
        #endregion

        //--------------------- public methods (this) --------------------- 

        #region  Main Properties

        public BuiltInCategory GetBuiltInCategory()
        {
            return BuiltInCategory.OST_Doors;
        }

        public void SetFamily(Family family)
        {
            if (family == null)
                return;

            _family = family;
            Family_Name = family.Name;
        }

        public Family GetFamily()
        {
            return _family;
        }

        public string GetSymbolName()
        {
            string typeName = "";

            //---------- назначение ---------------
            switch (WoodDoorPurpose)
            {
                case WoodDoorPurpose.DN:
                    typeName += "Н";
                    break;
                case WoodDoorPurpose.DV:
                    typeName += "Вх";
                    break;
                case WoodDoorPurpose.DM:
                    typeName += "M";
                    break;
                case WoodDoorPurpose.DS:
                    typeName += "Вв";
                    break;
                default:
                    break;

            }

            //-------- размеры ------------------

            typeName += $"_{_doorLength}";
            if (DoorLeave1.Length != DoorLeave2.Length && DoorLeave2.Length > 0)
            {
                int maxLeaveLength = Math.Max(DoorLeave1.Length, DoorLeave2.Length);
                typeName += $"({maxLeaveLength})";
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
            if (Doorsill) typeName += "_Прг";
            else typeName += "_Бпр";

            //---------- остекленность --------------
            if (GlassedDoor) typeName += "_О";
            else typeName += "_Г";

            // ----------- фрамуга ------------
            if (TransomHight != 0) typeName += "_Ф";

            return typeName;
        }

        public string GetName()
        {
            string name;

            // ----------- назначение двери ------------
            name = EnumExtensions.GetEnumDescription(WoodDoorPurpose);

            // ----------- число полотен ------------
            if (DoorLeave2.Length == 0) name += " 1";            
            else name += " 2";
            
            //------------ направление и способ открывания -------------
            if (DoorLeave2.Length == 0)
            {
                if (DoorOpensToLeft)
                    name += " Рл";
                else name += " Рп";
            }
            else
            {
                if (DoorLeave1.Length > DoorLeave2.Length) name += " Рл";
                if (DoorLeave1.Length < DoorLeave2.Length) name += " Рп";
            }
            //---------- размер проема --------------
            name += $" {DoorHight/10}х{_doorLength/10}";

            //---------- остекленность   --------------
            if (GlassedDoor)  name += " О";
            else name += " Г";
            // ----------- порог ------------
            
            switch (DoorsillType)
            {
                case DoorsillType.RgD:
                    {
                        name += " Пр";
                        break;
                    }
                case DoorsillType.DrD:
                    {
                        name += " По";
                        break;
                    }
                default:
                    {
                        name += " ПрБ";
                        break;
                    }
            }

            //---------- , главная створка {max} мм  --------------
            if (DoorLeave2.Length != 0)
            {
                int max = Math.Max(DoorLeave1.Length, DoorLeave2.Length);
                name += $", главная створка {max} мм";
            }

            //---------- , высота фрамуги {DoorTransomHight} мм   --------------
            if (TransomHight != 0) name += $", высота фрамуги {TransomHight} мм";
            
            //-----------------------------------------------------------------------------------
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
            if (TransomHight > 0) transom = TransomHight + _doorFrameLength; 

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


            _doorLength = 2 * _doorFrameLength + DoorLeave1.Length + DoorLeave2.Length + 2 * InstalGapLength;
            DoorHight = DoorLeave1.Hight + _doorFrameLength + transom + InstalGapHight;
        }

    }

    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum WoodDoorPurpose
    {
        [Description("ДН")]
        DN,

        [Description("ДВ")]
        DV,

        [Description("ДМ")]
        DM,

        [Description("ДС")]
        DS
    } 

    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum DoorsillType
    {
        [Description("Без порога")]
        WthD,

        [Description("Обычный порог")]
        RgD,

        [Description("Опускающийся порог")]
        DrD
    }

}
