using Autodesk.Revit.DB;

using System;
using System.ComponentModel;

namespace DOOR_TYPE_CREATOR
{
    public class PVCDoor : IDoor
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
        [Description("ДБН - дверной блок наружный (группа А)" +
            "\nДБВ - дверной блок внутренний (группа Б)" +
            "\nДБМ - дверной блок межкомнатный (группа В)")]
        public PVCDoorPurpose PVCDoorPurpose { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Вид заполнения дверного полотна")]
        [Description("Г - глухое" +
            "\nО - остекленное" +
            "\nКм - комбинированное\r\n")]
        public PVCDesignExecution DesignExecution { get; set; }


        [Category("3) Основные параметры")]
        [DisplayName("Взломоустойчивость")]
        [TypeConverter(typeof(BoolTypeConverter))]
        public bool BurglarResistant { get; set; }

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
        public int InstalGapLength { get; private set; }

        [Category("5) Дополнительные размеры")]
        [DisplayName("Высота монтажного зазора")]
        [Description("Ширина горизонтального монтажного зазора")]
        public int InstalGapHight { get; private set; }
        #endregion

        #endregion

        #region Constructor
        public PVCDoor(Config config)
        {
            _config = config;
            InitPrivateFields();
        }
        private void InitPrivateFields()
        {
            _doorFrameLength = _config.PVCDoor_DoorFrameLength;
            TechnicalStandart = _config.PVCDoor_TechnicalStandart;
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
            switch (PVCDoorPurpose)
            {
                case PVCDoorPurpose.DBN:
                    typeName += "Н";
                    break;
                case PVCDoorPurpose.DBV:
                    typeName += "В";
                    break;
                case PVCDoorPurpose.DBM:
                    typeName += "М";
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
            typeName += $"_{EnumExtensions.GetEnumDescription(DesignExecution)}";

            // ----------- фрамуга ------------
            if (TransomHight != 0) typeName += "_Ф";

            //---------- взломоустойчивость   --------------
            if (BurglarResistant) typeName += "_ВУ";

            return typeName;
        }

        public string GetName()
        {
            string name;

            // ----------- назначение двери ------------
            name = EnumExtensions.GetEnumDescription(PVCDoorPurpose);

            // ----------- по способу открывания ------------
            name += " Р";


            // ----------- количество полотен ------------
            if (DoorLeave2.Length == 0) name += " Оп";
            else name += " Дп";

            //------------ направление открывания -------------
            if (DoorLeave2.Length == 0)
            {
                if (DoorOpensToLeft) name += " Л";
                else name += " Пр";
            }
            else
            {
                if (DoorLeave1.Length > DoorLeave2.Length) name += " Л";
                if (DoorLeave1.Length < DoorLeave2.Length) name += " Пр";
            }

            // ----------- порог ------------
            if (Doorsill) name += " П";
            else name += " Брг";

            //---------- наличие фрамуги   --------------
            if (TransomHight != 0) name += " Ф";

            // --------- способы открывания дверей ------------
            name += " Р";

            //---------- размер проема --------------
            name += $" {DoorHight}х{_doorLength}";
            
            //---------- , главная створка {max} мм  --------------
            if (DoorLeave2.Length != 0)
            {
                int max = Math.Max(DoorLeave1.Length, DoorLeave2.Length);
                name += $", главная створка {max} мм";
            }

            //---------- , высота фрамуги {DoorTransomHight} мм   --------------
            if (TransomHight != 0) name += $", высота фрамуги {TransomHight} мм";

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
            if (DesignExecution == PVCDesignExecution.Glassed) return LeaveType.GlassedAndGlassed;
            else if (DesignExecution == PVCDesignExecution.Combined) return LeaveType.GlassedAnsNoGlassed;
            else return LeaveType.NoGlassedAndNoGlassed;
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
            if (TransomHight > 0 )transom = TransomHight + _doorFrameLength;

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
    public enum PVCDoorPurpose
    {
        [Description("ДБН")]
        DBN,

        [Description("ДБВ")]
        DBV,

        [Description("ДБМ")]
        DBM,
    }

    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum PVCDesignExecution
    {
        [Description("Г")]
        Closed,

        [Description("О")]
        Glassed,

        [Description("Км")]
        Combined,
    }
}

   

