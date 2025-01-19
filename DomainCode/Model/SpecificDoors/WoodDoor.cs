using Autodesk.Revit.DB;

using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace DOOR_TYPE_CREATOR
{
    public class WoodDoor : IDoor
    {
        #region Private Field
        private Family _family;
        private DoorType DoorType { get; set; } = DoorType.WOOD;
        #endregion

        #region Public Field

        [Category("1) Семейство")]
        [DisplayName("Имя семейства")]
        [Description("Имя семейства")]
        [ReadOnly(false)]
        public string Family_Name { get; private set; }

        [Category("2) Текст")]
        [DisplayName("ADSK_Наименование")]
        [Description("ADSK_Наименование")]
        [ReadOnly(false)]
        public string Name { get; private set; } = "наименование";

        [Category("2) Текст")]
        [DisplayName("ADSK_Обозначение")]
        [Description("ГОСТ, ТУ, СТО и др.")]
        public string TechnicalStandart { get; } = "ГОСТ на дерево";

        [Category("3) Основные параметры")]
        [DisplayName("Назначение")]
        [Description("Тип дверного блока")]
        public WoodDoorPurpose woodDoorPurpose { get; set; }

        //SIZE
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
        public bool Doorsill 
        { 
            get 
            { 
                return _doorsill; 
            } 
            set
            { 
                if (!value)
                _droppingDoorsill = false;
                _doorsill = value;
            }
        }
        private bool _doorsill = false;


        [Category("5) Дополнительные данные")]
        [DisplayName("Порог опускающийся")]
        [Description("Опускающийся дверной порог " +
            "(„падающий порог”)\r\n– оптимальное решение для случаев, когда установка " +
            "обычного порога невозможна по техническим причинам или для учреждений в " +
            "которых необходимо обеспечить беспрепятственное передвижение инвалидным, " +
            "детским колясками и другому транспорту (например, больницы, медицинские и др.")]
        [TypeConverter(typeof(BoolTypeConverter))]
        [Browsable (true)]
        public bool DroppingDoorsill {
            get
            {
                if(Doorsill) return _droppingDoorsill;
                else return false;
            }
            set
            {
                if (Doorsill) _droppingDoorsill = value;
                else _droppingDoorsill = false;
            } 
        } 
        private bool _droppingDoorsill;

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
            //реализовать конструктор имени типа
            return "Имя типа";
        }

        public Dictionary<string, string> GetSymbolParamsAndValues()
        {
            Dictionary<string, string> _paramsAndValuesDict = new Dictionary<string, string>
            {
                {"ADSK_Марка", "новая марка" },
                {"ADSK_Обозначение", "новое обозначение" },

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


            DoorLength = 2 * DoorFrameLength + DoorLeave1.Length + DoorLeave2.Length + 2 * InstalGapLength;
            DoorHight = DoorLeave1.Hight + DoorFrameLength + transom + InstalGapHight;
        }
        
    }

    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum WoodDoorPurpose
    {
        [Description("ДН - дверной блок наружный входной в здание")]
        DN,

        [Description("ДВ - дверной блок внутренний входной в кватиры" +
            " и в помещения общественных, производственных зданий и cооружений")]
        DV,

        [Description("ДМ - дверной блок межкомнатный")]
        DM,

        [Description("ДС - дверной блок санузлов")]
        DS
    }

}
