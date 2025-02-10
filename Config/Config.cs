using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOOR_TYPE_CREATOR
{
    public class Config
    {
        #region Form

        #region Family Names
        public string OneLeaveDoorName { get; private set; } = "KRGP_Дверь_Однопольная";
        public string TwoLeaveDoorName { get; private set; } = "KRGP_Дверь_Двупольная";
        #endregion

        #region Descriptions
        public string SymbolNameConstructor { get; private set; } = "<Поле1>_<Поле2>_<Поле3>_<Поле4>_<Поле5>_<Поле6>_<Поле7>\r\n" +
            "где:\r\n" +
            "Поле 1 - “Н” - наружная, “Вн” - внутренняя, “Вх” - входная, “Вв” - вспомогательная, “УЗ” - усиленная, “П” - пожарная, “М” - межкомнатная\r\n" +
            "Поле 2 - Ширина х Высота проема\r\n" +
            "Поле 3 - “Л” - левая, “П” - правая\r\n" +
            "Поле 4 - Предел огнестойкости, если дверь противопожарная\r\n" +
            "Поле 5 - “Пр” - с порогом, “Бпр” - без порога\r\n" +
            "Поле 6 - “О” - остекленная, “Км” - комбинированная, “Г” - глухая\r\n" +
            "Поле 7 - “Ф“ - с фрамугой (при ее наличии)\r\n" +
            "+ дополнительные поля\r\n" +
            "Примеры:\r\n" +
            "“Вн_1000х2100_Л_EI30_Пр_Г”,\r\n" +
            "“Н_900х2400_П_Бпр_Г_Ф”.";
        #endregion

        //типы дверей
        #region ComboBoxes 
        public int DoorTypeCmBoxSelectedIndex = 0;

        public int MinDoorTransomHight = 200;
        public int MaxDoorTransomHight = 600;
        public int DoorTransomHightStep = 50;

        public int MinOneDoorLeaveLength = 500;
        public int MinDoorLeaveLength = 300;
        public int MaxDoorLeaveLength = 1000;
        public int DoorLeaveLengthStep = 200;

        public int MinSteelDoorLeaveHight = 2050;
        public int MaxSteelDoorLeaveHight = 2350;
        public int SteelDoorLeaveHightStep = 300;

        public int MinWoodDoorLeaveHight = 2040;
        public int MaxWoodDoorLeaveHight = 2340;
        public int WoodDoorLeaveHightStep = 300;

        public int MinAlumDoorLeaveHight = 2020;
        public int MaxAlumDoorLeaveHight = 2320;
        public int AlumDoorLeaveHightStep = 300;

        public int MinPVCDoorLeaveHight = 2030;
        public int MaxPVCDoorLeaveHight = 2330;
        public int PVCDoorLeaveHightStep = 300;

        public string FirstDoorLeave_comboBox_Text = "800";
        public string SecondDoorLeave_comboBox_Text = "800";
        public string DoorLeavesSum_comboBox_Text = "1600";
        public string DoorLeaveHight_comboBox_Text = "2200";
        public string DoorTransom_comboBox_Text = "0";
        #endregion

        #region ControlSize
        public int DoorType_comboBox_DropDownWidth = 400;

        #endregion

        //когда курсор наведен на кнопку создания нового типа если нажать на F2, откроется эта ссылка
        public string SymbolNameDefine_richTextBox1_URL = "https://example.com";

        #endregion

        #region SpecificDoors

        #region WoodDoor
        public int WoodDoor_DoorFrameLength = 40;
        public string WoodDoor_TechnicalStandart = "ГОСТ 475-2016";
        #endregion


        #region SteelDoor
        public int SteelDoor_DoorFrameLength = 30;
        public string SteelDoor_TechnicalStandart = "ГОСТ Р 57327-2016";
        #endregion


        #region Steel_FireResistDoor_Individual
        public int Steel_FireResistDoor_Individual_DoorFrameLength = 30;
        public string Steel_FireResistDoor_Individual_TechnicalStandart = "Индвидуальное изготовление";
        #endregion

        #region Steel_FireResistDoor_GOST
        public int Steel_FireResistDoor_GOST_DoorFrameLength = 30;
        public string Steel_FireResistDoor_GOST_TechnicalStandart = "ГОСТ Р 57327-2016";
        #endregion

        #region PVCDoor
        public int PVCDoor_DoorFrameLength = 50;
        public string PVCDoor_TechnicalStandart = "ГОСТ 30970-2023";
        #endregion

        #region AlumDoor
        public int AlumDoor_DoorFrameLength = 60;
        public string AlumDoor_TechnicalStandart = "ГОСТ 23747-2015";
        #endregion

        #region Alum_FireResistDoor_Individual
        public int Alum_FireResistDoor_Individual_DoorFrameLength = 60;
        public string Alum_FireResistDoor_Individual_TechnicalStandart = "Индвидуальное изготовление";
        #endregion



        #endregion

    }
}
