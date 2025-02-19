using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;

namespace DOOR_TYPE_CREATOR
{
    public class Config
    {
        public static string ConfigPath = "C:\\Users\\DEMENTEVMAX1\\OneDrive\\Programing\\_DATA_DOOR_TYPE_CREATOR\\Config.xlsx";

        #region Form

        #region Family Names
        [Description("Адрес семейства однопольной двери")]
        public string OneLeaveDoorFamilyPath { get; set; }

        public string OneLeaveDoorName { get { return Path.GetFileNameWithoutExtension(OneLeaveDoorFamilyPath); } }

        [Description("Адрес семейства двупольной двери")]
        public string TwoLeaveDoorFamilyPath { get; set; }

        public string TwoLeaveDoorName { get { return Path.GetFileNameWithoutExtension(TwoLeaveDoorFamilyPath); } }

        #endregion

        #region Descriptions
        [Description("Конструктор имени типа")]
        public string SymbolNameConstructor { get; set; }
        #endregion

        //типы дверей
        #region ComboBoxes 
        [Description("Какой тип двери будет установлен по-умолчанию")]
        public int DoorTypeCmBoxSelectedIndex { get; set; }
        [Description("Минимальная высота фрамуги")]
        public int MinDoorTransomHight { get; set; }
        [Description("Максимальная высота фрамуги")]
        public int MaxDoorTransomHight { get; set; }
        [Description("Шаг изменения высоты фрамуги")]
        public int DoorTransomHightStep { get; set; }

        [Description("Минимальная ширина полотна (однопольная дверь)")]
        public int MinOneDoorLeaveLength { get; set; }
        [Description("Минимальная ширина полотна")]
        public int MinDoorLeaveLength { get; set; }
        [Description("Максимальная ширина полотна")]
        public int MaxDoorLeaveLength { get; set; }
        [Description("Шаг изменения ширины полотна")]
        public int DoorLeaveLengthStep { get; set; }

        [Description("Минимальная высота полотна стальной двери")]
        public int MinSteelDoorLeaveHight { get; set; }
        [Description("Максимальная высота полотна стальной двери")]
        public int MaxSteelDoorLeaveHight { get; set; }
        [Description("Шаг изменения высоты полотна стальной двери")]
        public int SteelDoorLeaveHightStep { get; set; }

        [Description("Минимальная высота полотна деревянной двери")]
        public int MinWoodDoorLeaveHight { get; set; }
        [Description("Максимальная высота полотна деревянной двери")]
        public int MaxWoodDoorLeaveHight { get; set; }
        [Description("Шаг изменения высоты полотна деревянной двери")]
        public int WoodDoorLeaveHightStep { get; set; }

        [Description("Минимальная высота полотна алюминиевой двери")]
        public int MinAlumDoorLeaveHight { get; set; }
        [Description("Максимальная высота полотна алюминиевой двери")]
        public int MaxAlumDoorLeaveHight { get; set; }
        [Description("Шаг изменения высоты полотна алюминиевой двери")]
        public int AlumDoorLeaveHightStep { get; set; }

        [Description("Минимальная высота полотна ПВХ двери")]
        public int MinPVCDoorLeaveHight { get; set; }
        [Description("Максимальная высота полотна ПВХ двери")]
        public int MaxPVCDoorLeaveHight { get; set; }
        [Description("Шаг изменения высоты полотна ПВХ двери")]
        public int PVCDoorLeaveHightStep { get; set; }

        [Description("Начальной значение ширины левого полтна")]
        public string FirstDoorLeave_comboBox_Text { get; set; }
        [Description("Начальной значение ширины правого полтна")]
        public string SecondDoorLeave_comboBox_Text { get; set; }
        [Description("Начальной значение высоты полотен")]
        public string DoorLeaveHight_comboBox_Text { get; set; }
        [Description("Начальной значение высоты фрамуги")]
        public string DoorTransom_comboBox_Text { get; set; }
        #endregion

        #region ControlSize
        [Description("Ширина выпадающего списка типов дверей (пикселей)")]
        public int DoorType_comboBox_DropDownWidth { get; set; }

        #endregion

        [Description("Когда курсор наведен на кнопку создания нового типа если нажать на F2, откроется эта ссылка")]
        public string SymbolNameDefine_richTextBox1_URL { get; set; }

        #endregion

        #region SpecificDoors

        #region WoodDoor
        [Description("Ширина рамы деревянной двери")]
        public int WoodDoor_DoorFrameLength { get; set; }
        [Description("ГОСТ на деревянную дверь")]
        public string WoodDoor_TechnicalStandart { get; set; }
        #endregion


        #region SteelDoor
        [Description("Ширина рамы сталььной двери")]
        public int SteelDoor_DoorFrameLength { get; set; }
        [Description("ГОСТ на стальную дверь")]
        public string SteelDoor_TechnicalStandart { get; set; }
        #endregion


        #region Steel_FireResistDoor_Individual
        [Description("Ширина рамы стальной противопожарной двери индивидуального изготовления")]
        public int Steel_FireResistDoor_Individual_DoorFrameLength { get; set; }
        [Description("ГОСТ на стальную противопожарную дверь индивидуального изготовления")]
        public string Steel_FireResistDoor_Individual_TechnicalStandart { get; set; }
        #endregion

        #region Steel_FireResistDoor_GOST
        [Description("Ширина рамы стальной противопожарной двери")]
        public int Steel_FireResistDoor_GOST_DoorFrameLength { get; set; }
        [Description("ГОСТ на стальную противопожарную дверь")]
        public string Steel_FireResistDoor_GOST_TechnicalStandart { get; set; }
        #endregion

        #region PVCDoor
        [Description("Ширина рамы ПВХ двери")]
        public int PVCDoor_DoorFrameLength { get; set; }
        [Description("ГОСТ на ПВХ дверь")]
        public string PVCDoor_TechnicalStandart { get; set; }
        #endregion

        #region AlumDoor
        [Description("Ширина рамы алюминиевой двери")]
        public int AlumDoor_DoorFrameLength { get; set; }
        [Description("ГОСТ на алюминиевую дверь")]
        public string AlumDoor_TechnicalStandart { get; set; }
        #endregion

        #region Alum_FireResistDoor_Individual
        [Description("Ширина рамы алюминиевой противопожарной двери индивидуального изготовления")]
        public int Alum_FireResistDoor_Individual_DoorFrameLength { get; set; }
        [Description("ГОСТ на алюминиевую противопожарную дверь индивидуального изготовления")]
        public string Alum_FireResistDoor_Individual_TechnicalStandart { get; set; }
        #endregion



        #endregion


        public void SaveToExcel(string filePath)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Config");

                int row = 1;
                worksheet.Cells[row, 1].Value = "Property \r\n(этот столбец не изменять)";
                worksheet.Cells[row, 2].Value = "Name\r\n(Вспомогательное описание, \r\nможно менять)";
                worksheet.Cells[row, 3].Value = "Value\r\n(Значения, можно менять)";
                worksheet.Cells[row, 4].Value = "Строки можно менять местами, раскрашивать, метять толщину рамок ячеек";
                row++;

                List<PropertyInfo> configProperties = this.GetType().GetProperties().ToList();

                foreach (PropertyInfo property in configProperties)
                {
                    string modifiedValue = property.GetValue(this).ToString();
                    worksheet.Cells[row, 1].Value = property.Name;
                    worksheet.Cells[row, 2].Value = property.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    worksheet.Cells[row, 3].Value = modifiedValue;
                    row++;
                }
                FileInfo file = new FileInfo(filePath);
                package.SaveAs(file);
            }
        }

        public void LoadFromExcel(string filePath)
        {
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int row = 2;
                string unrecognizedParameters = "";
                string notConvertedValues = "";

                while (worksheet.Cells[row, 1].Text != string.Empty)
                {
                    string propertyName = worksheet.Cells[row, 1].Text;
                    string value = worksheet.Cells[row, 3].Text;

                    PropertyInfo property = this.GetType().GetProperty(propertyName);

                    if (property != null && property.CanWrite)
                    {
                        try
                        {
                            object typedValue = Convert.ChangeType(value, property.PropertyType);
                            property.SetValue(this, typedValue);
                        }
                        catch (Exception ex)
                        {
                            notConvertedValues += $"row: {row}, Property name:{propertyName}, value: {value}\n{ex.Message}\n";
                        }
                    }
                    else
                    {
                        unrecognizedParameters += $"row: {row}, {propertyName}\n";
                    }
                    row++;
                }
                if (!string.IsNullOrEmpty(unrecognizedParameters + notConvertedValues))
                    throw new Exception($"Нераспознанные параметры:\n{unrecognizedParameters}." +
                        $"\nНе удаллось преобразовать значения:\n{notConvertedValues}");


            }
        }
    }
}
