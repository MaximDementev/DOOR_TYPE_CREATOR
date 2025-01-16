using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace DOOR_TYPE_CREATOR
{

    public partial class NewDoorTypeForm : System.Windows.Forms.Form
    {

        #region Private Fields
        private Family _specificFamily;
        private IDoor _specificDoor = new SteelDoor();

        private NewSymbolCommand_EventHandler _newSymbolCommand_EventHandler;
        private Document _doc;
        private static string _familyName = "ADSK_Дверь_ПроемПрямоугольный";
        #endregion

        #region Constructor
        public NewDoorTypeForm (Document doc, NewSymbolCommand_EventHandler newSymbolCommand_eventHandler)
        {
            _doc = doc;
            _newSymbolCommand_EventHandler = newSymbolCommand_eventHandler;
            FindSpecificFamily();

            InitializeComponent();
            InitComboBoxes();

            Door_propertyGrid.SelectedObject = _specificDoor;
            Door_propertyGrid.Refresh();

            InitEvents();

            UpdateDoorFields();
            UpdatePropertyGrid();
        }
        private void InitComboBoxes()
        {
            DoorType_comboBox.DataSource = Enum.GetValues(typeof(DoorType));
            DoorType doorType = (DoorType)Enum.Parse(typeof(DoorType), DoorType_comboBox.Text);
            DoorSubType_comboBox.DataSource = DoorSubType.GetDoorSubTypes(doorType);
            FireResistanseType_comboBox.DataSource = Enum.GetValues(typeof(FireResistance));

            DoorSubType_comboBox.DropDownWidth = 350;
            oneDoorLeave_radioButton.Checked = true;
            DoorOpensToLeft_checkBox.Visible = true;
            twoDoorLeave_radioButton.Checked = false;
            plus_label.Visible = false;
            RightDoorLeave_label.Visible = false;
            equals_label.Visible = false;
            DoorLeavesSum_label.Visible = false;
            SecondDoorLeave_textBox.Visible = false;
            DoorLeavesSum_textBox.Visible = false;

            FirstDoorLeave_textBox.Text = "800";
            SecondDoorLeave_textBox.Text = "800";
            DoorLeavesSum_textBox.Text = "1600";
            DoorLeaveHight_textBox.Text = "2200";
            DoorTransom_textBox.Text = "0";
            Rounding_comboBox.Text = "5";
        }

        private void FindSpecificFamily()
        {
            Family family = new FilteredElementCollector(_doc)
                .OfClass(typeof(Family))
                .OfCategory(BuiltInCategory.OST_Doors)
                .Cast<Family>()
                .First(it => it.Name == _familyName);

            if (family == null) { throw new Exception($"Не найдено семейство {_familyName}"); }

            _specificFamily = family;
        }
        private void InitEvents()
        {
            DoorType_comboBox.SelectedIndexChanged += DoorType_comboBox_changed;
            DoorSubType_comboBox.SelectedIndexChanged += justUpdateDataAndGrid;
            FireResistanseType_comboBox.SelectedIndexChanged += justUpdateDataAndGrid;

            oneDoorLeave_radioButton.CheckedChanged += oneDoorLeave_radioButton_changed;
            DoorOpensToLeft_checkBox.CheckedChanged += justUpdateDataAndGrid;
            Doorsill_checkBox.CheckedChanged += justUpdateDataAndGrid;

            FirstDoorLeave_textBox.TextChanged += DoorLeaveTransomSizes_changed;
            SecondDoorLeave_textBox.TextChanged += DoorLeaveTransomSizes_changed;
            DoorLeaveHight_textBox.TextChanged += DoorLeaveTransomSizes_changed;
            DoorTransom_textBox.TextChanged += DoorLeaveTransomSizes_changed;

            Rounding_comboBox.TextChanged += RoundingCheck;
        }
        #endregion


        private static string GetEnumDescription(Enum value)
        {
            var fieldInfo = value.GetType().GetField(value.ToString());
            if (fieldInfo == null) return value.ToString();

            var attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : value.ToString();
        }

        //--------------------- buttons --------------------- 


        //--------------------- eventsMethods --------------------- 

        private void DoorType_comboBox_changed(object sender, EventArgs e)
        {
            DoorSubType_comboBox.DataSource = DoorSubType.GetDoorSubTypes(
                (DoorType)Enum.Parse(typeof(DoorType), DoorType_comboBox.Text)
                );
            FireResistanceVisibleFromDoorType();
            DoorSubType_comboBox.Refresh();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void oneDoorLeave_radioButton_changed(object sender, EventArgs e)
        {
            DoorLeavesNumberRefresh();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void DoorLeaveTransomSizes_changed(object sender, EventArgs e)
        {
            ReCalcDoorSizes();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void justUpdateDataAndGrid(object sender, EventArgs e)
        {
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void RoundingCheck(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(Rounding_comboBox.Text) ||
                !Rounding_comboBox.Text.All(char.IsDigit) ||
                Rounding_comboBox.Text == "0")
            { Rounding_comboBox.Text = "1"; }
            double value = int.Parse(Rounding_comboBox.Text);
            double step = 1;
            value = Math.Floor(value / step) * step;
            ReCalcDoorSizes();
        }


        // private eventsMethods

        private void DoorLeavesNumberRefresh()
        {
            if (oneDoorLeave_radioButton.Checked)
            {
                plus_label.Visible = false;
                RightDoorLeave_label.Visible = false;
                equals_label.Visible = false;
                DoorLeavesSum_label.Visible = false;
                SecondDoorLeave_textBox.Visible = false;
                DoorLeavesSum_textBox.Visible = false;
                DoorOpensToLeft_checkBox.Visible = true;
            }
            else
            {
                plus_label.Visible = true;
                RightDoorLeave_label.Visible = true;
                equals_label.Visible = true;
                DoorLeavesSum_label.Visible = true;
                SecondDoorLeave_textBox.Visible = true;
                DoorLeavesSum_textBox.Visible = true;
                DoorOpensToLeft_checkBox.Visible = false;
            }
        }

        private async void ReCalcDoorSizes()
        {
            await Task.Delay(1000);

            RoundValueInComboBox(FirstDoorLeave_textBox);
            RoundValueInComboBox(SecondDoorLeave_textBox);
            RoundValueInComboBox(DoorLeaveHight_textBox);
            RoundValueInComboBox(DoorTransom_textBox);

            int firstLeave = int.Parse(FirstDoorLeave_textBox.Text);
            int secondLeave = int.Parse(SecondDoorLeave_textBox.Text);

            DoorLeavesSum_textBox.Text = (firstLeave + secondLeave).ToString();
            DoorLeavesSum_textBox.Refresh();
        }

        private void FireResistanceVisibleFromDoorType()
        {
            DoorType doorType = (DoorType)Enum.Parse(typeof(DoorType), DoorType_comboBox.Text);
            if (doorType == DoorType.WOOD ||
                doorType == DoorType.PVC)
            {
                FireResistance_label.Visible = false;
                FireResistanseType_comboBox.Visible = false;
                FireResistanseType_comboBox.Text = FireResistance.none.ToString();
            }
            else
            {
                FireResistance_label.Visible = true;
                FireResistanseType_comboBox.Visible = true;
            }
        }

        private void RoundValueInComboBox(System.Windows.Forms.Control control)
        {
            if (control == Rounding_comboBox)
                return;

            if (String.IsNullOrEmpty(control.Text) ||
                !control.Text.All(char.IsDigit))
            { control.Text = "0"; }

            double value = GetValueFromBox(control);

            double step = int.Parse(Rounding_comboBox.Text);

            value = Math.Floor(value / step) * step;

            control.Text = value.ToString();
        }

        private int GetValueFromBox(System.Windows.Forms.Control control)
        {
            if (String.IsNullOrEmpty(control.Text) ||
                !control.Text.All(char.IsDigit) ||
                control.Text == "0")
                return 0;

            return int.Parse(control.Text);
        }

        //--------------------- private methods about Door --------------------- 

        private void UpdateDoorFields()
        {
            //_superDoor.DoorType = (DoorType)Enum.Parse(typeof(DoorType), DoorType_comboBox.Text);
            //_superDoor.Definition = DoorSubType_comboBox.Text;


            //_superDoor.doorLeave1.Length = GetValueFromBox(FirstDoorLeave_textBox);
            //_superDoor.doorLeave1.Hight = GetValueFromBox(DoorLeaveHight_textBox);
            //_superDoor.doorLeave1.DoorLeaveType = DoorSubType.GetDoorLeaveTypeByDefinition(DoorSubType_comboBox.Text);
            //if (twoDoorLeave_radioButton.Checked)
            //{
            //    _superDoor.doorLeave2.Length = GetValueFromBox(SecondDoorLeave_textBox);
            //    _superDoor.doorLeave2.Hight = GetValueFromBox(DoorLeaveHight_textBox);
            //    _superDoor.doorLeave2.DoorLeaveType = DoorSubType.GetDoorLeaveTypeByDefinition(DoorSubType_comboBox.Text);
            //}
            //else
            //{
            //    _superDoor.doorLeave2.Length = 0;
            //    _superDoor.doorLeave2.Hight = 0;
            //}


            //_superDoor.Doorsill = Doorsill_checkBox.Checked;
            //_superDoor.SetDoorTransomHight(GetValueFromBox(DoorTransom_textBox));

            //if (oneDoorLeave_radioButton.Checked)
            //{ _superDoor.DoorOpensToLeft = DoorOpensToLeft_checkBox.Checked; }

            //_superDoor.SetFireResistance(
            //    (FireResistance)Enum.Parse
            //(typeof(FireResistance), FireResistanseType_comboBox.Text)
            //);
        }

        private void UpdatePropertyGrid()
        {
            Door_propertyGrid.Refresh();
        }

        private void NewSymbol_button_Click(object sender, EventArgs e)
        {
            //    _specificDoor = _superDoor.GetSpecificDoor();
            //    NewSymbol();
            //    SetParamsToSymbol();
        }

        private void NewSymbol()
        {
            _newSymbolCommand_EventHandler?.Raise(_specificDoor);
        }

        private void SetParamsToSymbol ()
        {
            //сделать новый хендлер для заполнения параметров
        }
    }
}
