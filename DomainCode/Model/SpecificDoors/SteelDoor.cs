using Autodesk.Revit.DB;

using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace DOOR_TYPE_CREATOR
{
    public class SteelDoor : IDoor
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
        public string Symbol_Name { get; private set; }

        [Category("2) Текст")]
        [DisplayName("ADSK_Наименование")]
        [Description("ADSK_Наименование")]
        [ReadOnly(false)]
        public string Name { get; private set; } = "наименование";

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
        [Description("Тип стального блока")]
        public SteelDoorPurpose steelDoorPurpose { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Вариант конструктивного исполнения")]
        public DesignExecution designExecution { get; set; }

        [Category("3) Основные параметры")]
        [DisplayName("Взломоустойчивость")]
        [TypeConverter(typeof(BoolTypeConverter))]
        public bool BurglarResistant { get; set; }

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
            string name;
            // реализовать конструктор имени типа
            return "Имя типа";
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


            _doorLength = 2 * DoorFrameLength + DoorLeave1.Length + DoorLeave2.Length + 2 * InstalGapLength;
            DoorHight = DoorLeave1.Hight + DoorFrameLength + transom + InstalGapHight;

            Symbol_Name = GetSymbolName();
        }

    }


    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum SteelDoorPurpose
    {
        [Description("ДСН А - дверной стальной блок наружный (группы А)")]
        DSN_A,

        [Description("ДСВх Б - дверной стальной блок входной " +
            "с лестничной клетки (группы Б)")]
        DSV_B,

        [Description("ДСВ В - дверной стальной блок внутренний (группы В)")]
        DSV_V,

        [Description("ДСВв В1 - дверной стальной блок внутренний " +
            "для вспомогательных помещений (группа В1; чердаков, подвалов, " +
            "технических этажей, тамбуров)")]
        DSVv_V1,

        [Description("ДСУЗ Г - дверной стальной блок с усиленными " +
            "защитными функциями (группа Г)")]
        DSUZ_G,
    }

    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum DesignExecution
    {
        [Description("П2лс - с полотнами из двух стальных листов")]
        P2ls,

        [Description("Пкомб - комбинированный")]
        Pcomb,

        [Description("Псп - с дверным полотном типа \"сэндвич\"")]
        Psp
    }
}
