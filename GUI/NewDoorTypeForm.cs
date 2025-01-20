using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using Autodesk.Revit.DB;

namespace DOOR_TYPE_CREATOR
{

    public partial class NewDoorTypeForm : System.Windows.Forms.Form
    {

        #region Private Fields

        private NewSymbolCommand_EventHandler _newSymbolCommand_EventHandler;
        private Document _doc;

        private  List<string> familiesName = new List<string>();
        private  Dictionary<string, Family> familiesByFamilyDict = new Dictionary<string, Family>();
        private Family _specificFamily;

        private static IDoor[] _doors = 
            [
            new SteelDoor(), 
            new WoodDoor(), 
            new AlumDoor(),
            new PVCDoor(),
            new FireResistDoor_GOST(),
            new FireResistDoor_Individual(),
            ];
        private int DoorTypeCmBoxSelectedIndex = 0;

        #endregion

        #region Constructor
        public NewDoorTypeForm (Document doc, NewSymbolCommand_EventHandler newSymbolCommand_eventHandler)
        {
            this.TopMost = true;
            InitializeComponent();

            _doc = doc;
            _newSymbolCommand_EventHandler = newSymbolCommand_eventHandler;

            FindDoorFamilies();
            InitComboBoxes();
            InitEvents();

            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void InitComboBoxes()
        {
            DoorType_comboBox.DataSource = Enum.GetValues(typeof(DoorType));
            DoorType_comboBox.SelectedIndex = DoorTypeCmBoxSelectedIndex;
            DoorType_comboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            DoorType_comboBox.DropDownWidth = 400;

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
        private void FindDoorFamilies()
        {
            List<Family> families = new FilteredElementCollector(_doc)
                .OfClass(typeof(Family))
                .Cast<Family>() 
                .Where(f => f.FamilyCategory != null && f.FamilyCategory.Id.IntegerValue == (int)BuiltInCategory.OST_Doors)
                .ToList();


            if (families.Count == 0) throw new Exception($"Не найдено семейств, удовлетворяющих требованиям");

            foreach (Family family in families)
            {
                if (
                    !string.IsNullOrEmpty(family.Name)
                    //добавиь фильтрацию семейств, чтобы были только те,
                    //которые удовлетворяют нашим требовтаниям
                    )
                {
                    familiesByFamilyDict.Add(family.Name, family);
                    familiesName.Add(family.Name);

                }
            }

            _specificFamily = families.FirstOrDefault();
        }
        private void InitEvents()
        {
            DoorType_comboBox.SelectedIndexChanged += DoorType_comboBox_changed;

            oneDoorLeave_radioButton.CheckedChanged += OneDoorLeave_radioButton_changed;
            DoorOpensToLeft_checkBox.CheckedChanged += JustUpdateDataAndGrid;
            Doorsill_checkBox.CheckedChanged += JustUpdateDataAndGrid;

            FirstDoorLeave_textBox.TextChanged += DoorLeaveTransomSizes_changed;
            SecondDoorLeave_textBox.TextChanged += DoorLeaveTransomSizes_changed;
            DoorLeaveHight_textBox.TextChanged += DoorLeaveTransomSizes_changed;
            DoorTransom_textBox.TextChanged += DoorLeaveTransomSizes_changed;

            Rounding_comboBox.TextChanged += RoundingCheck;
        }
        
        #endregion

        //--------------------- buttons --------------------- 

        private void NewSymbol_button_Click(object sender, EventArgs e)
        {
            NewSymbol();
            //    SetParamsToSymbol();
        }

        private void NewSymbol()
        {
            _newSymbolCommand_EventHandler?.Raise(_doors[DoorTypeCmBoxSelectedIndex]);
        }

        private void SetParamsToSymbol()
        {
            //сделать новый хендлер для заполнения параметров
        }

        //--------------------- eventsMethods --------------------- 

        private void DoorType_comboBox_changed(object sender, EventArgs e)
        {
            DoorTypeCmBoxSelectedIndex = DoorType_comboBox.SelectedIndex;
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void DoorFamily_comboBox_changed(object sender, EventArgs e)
        {
            UpdatePropertyGrid();
        }

        private void OneDoorLeave_radioButton_changed(object sender, EventArgs e)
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

        private void JustUpdateDataAndGrid(object sender, EventArgs e)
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
            _doors[DoorTypeCmBoxSelectedIndex].SetFamily(_specificFamily);

            _doors[DoorTypeCmBoxSelectedIndex].SetLeave1Length(GetValueFromBox(FirstDoorLeave_textBox));
            _doors[DoorTypeCmBoxSelectedIndex].SetLeave1Hight(GetValueFromBox(DoorLeaveHight_textBox));

            _doors[DoorTypeCmBoxSelectedIndex].SetTransomHight(GetValueFromBox(DoorTransom_textBox));
            _doors[DoorTypeCmBoxSelectedIndex].SetDoorsill(Doorsill_checkBox.Checked);

            if (twoDoorLeave_radioButton.Checked)
            {
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Length(GetValueFromBox(FirstDoorLeave_textBox));
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Hight(GetValueFromBox(DoorLeaveHight_textBox));
            }
            else
            {
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Length(0);
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Hight(0);

                _doors[DoorTypeCmBoxSelectedIndex].SetOpensToLeft(DoorOpensToLeft_checkBox.Checked);
            }
        }

        private void UpdatePropertyGrid()
        {
            Door_propertyGrid.SelectedObject = null;
            Door_propertyGrid.SelectedObject = _doors[DoorTypeCmBoxSelectedIndex];
            Door_propertyGrid.Refresh();
        }

    }
}
