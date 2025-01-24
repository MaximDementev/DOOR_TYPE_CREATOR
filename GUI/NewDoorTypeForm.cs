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

        private string _oneLeaveDoorName = "KRGP_Дверь_Однопольная";
        private string _twoLeaveDoorName = "KRGP_Дверь_Двупольная";
        private Family _oneLeaveDoor;
        private Family _twoLeaveDoor;

        //комбобоксы
        private static int _minDoorTransomHight = 200;
        private static int _maxDoorTransomHight = 600;
        private static int _DoorTransomHightStep = 50;

        private static int _minDoorLeaveLength = 300;
        private static int _maxDoorLeaveLength = 1000;
        private static int _DoorLeaveLengthStep = 100;

        private static int _minDoorLeaveHight = 2050;
        private static int _maxDoorLeaveHight = 2400;
        private static int _DoorLeaveHightStep = 10;

        private static int _minDoorLeavesLength = 1200;
        private static int _maxDoorLeavesLength = 2000;
        private static int _DoorLeavesLengthStep = 100;

        public static Dictionary<ComboBox, DefineCombobox> ComboboxesDict = new Dictionary<ComboBox, DefineCombobox>();

        //типы дверей
        private static IDoor[] _doors = 
            [
            new SteelDoor(), 
            new WoodDoor(), 
            new AlumDoor(),
            new PVCDoor(),
            new Steel_FireResistDoor_GOST(),
            new Steel_FireResistDoor_Individual(),
            new Alum_FireResistDoor_Individual(),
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
                        
            DefineCombobox define_FirstDoorLeave_comboBox = new DefineCombobox
                (FirstDoorLeave_comboBox, _minDoorLeaveLength, _maxDoorLeaveLength, _DoorLeaveLengthStep);
            DefineCombobox define_SecondDoorLeave_comboBox = new DefineCombobox
                (SecondDoorLeave_comboBox, _minDoorLeaveLength, _maxDoorLeaveLength, _DoorLeaveLengthStep);
            DefineCombobox define_DoorLeavesSum_comboBox = new DefineCombobox
                (DoorLeavesSum_comboBox, _minDoorLeavesLength, _maxDoorLeavesLength, _DoorLeavesLengthStep);
            DefineCombobox define_DoorLeaveHight_comboBox = new DefineCombobox
                (DoorLeaveHight_comboBox, _minDoorLeaveHight, _maxDoorLeaveHight, _DoorLeaveHightStep);
            DefineCombobox define_DoorTransom_comboBox = new DefineCombobox
                (DoorTransom_comboBox, _minDoorTransomHight, _maxDoorTransomHight, _DoorTransomHightStep);

            DoorType_comboBox.DropDownWidth = 400;

            oneDoorLeave_radioButton.Checked = true;
            DoorOpensToLeft_checkBox.Visible = true;
            twoDoorLeave_radioButton.Checked = false;
            plus_label.Visible = false;
            RightDoorLeave_label.Visible = false;
            equals_label.Visible = false;
            DoorLeavesSum_label.Visible = false;
            SecondDoorLeave_comboBox.Visible = false;
            DoorLeavesSum_comboBox.Visible = false;

            FirstDoorLeave_comboBox.Text = "800";
            SecondDoorLeave_comboBox.Text = "800";
            DoorLeavesSum_comboBox.Text = "1600";
            DoorLeaveHight_comboBox.Text = "2200";
            DoorTransom_comboBox.Text = "0";
        }
        private void FindDoorFamilies()
        {
            List<Family> families = new FilteredElementCollector(_doc)
                .OfClass(typeof(Family))
                .Cast<Family>() 
                .Where(f => f.FamilyCategory != null && f.FamilyCategory.Id.IntegerValue == (int)BuiltInCategory.OST_Doors)
                .ToList();

            if (families.Count == 0) throw new Exception("Не найдено семейств дверей");

            string ErrorMessage = "";
            _oneLeaveDoor = families.FirstOrDefault(f => f.Name == _oneLeaveDoorName);
            if (_oneLeaveDoor == null) ErrorMessage += $"\nВ документе на найдено семейство \"{_oneLeaveDoorName}\"";
            _twoLeaveDoor = families.FirstOrDefault(f => f.Name == _twoLeaveDoorName);
            if (_twoLeaveDoor == null) ErrorMessage += $"\nВ документе на найдено семейство \"{_twoLeaveDoorName}\"";

            if (ErrorMessage != "") throw new Exception(ErrorMessage);



        }
        private void InitEvents()
        {
            DoorType_comboBox.SelectedIndexChanged += DoorType_comboBox_changed;

            oneDoorLeave_radioButton.CheckedChanged += OneDoorLeave_radioButton_changed;
            DoorOpensToLeft_checkBox.CheckedChanged += JustUpdateDataAndGrid;
            Doorsill_checkBox.CheckedChanged += JustUpdateDataAndGrid;

            FirstDoorLeave_comboBox.TextChanged += DoorLeaveSizesAndTransomSize_changed;
            SecondDoorLeave_comboBox.TextChanged += DoorLeaveSizesAndTransomSize_changed;
            DoorLeaveHight_comboBox.TextChanged += DoorLeaveSizesAndTransomSize_changed;
            DoorTransom_comboBox.TextChanged += DoorLeaveSizesAndTransomSize_changed;
        }
        
        #endregion

        //--------------------- buttons --------------------- 

        private void NewSymbol_button_Click(object sender, EventArgs e)
        {
            NewSymbol();
        }

        private void NewSymbol()
        {
            _newSymbolCommand_EventHandler?.Raise(_doors[DoorTypeCmBoxSelectedIndex]);
        }

        //--------------------- eventsMethods --------------------- 

        private void DoorType_comboBox_changed(object sender, EventArgs e)
        {
            DoorTypeCmBoxSelectedIndex = DoorType_comboBox.SelectedIndex;
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void OneDoorLeave_radioButton_changed(object sender, EventArgs e)
        {
            DoorLeavesNumberRefresh();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void DoorLeaveSizesAndTransomSize_changed(object sender, EventArgs e)
        {
            CheckControlValue(FirstDoorLeave_comboBox, _minDoorLeaveLength, _maxDoorLeaveLength);
            CheckControlValue(SecondDoorLeave_comboBox, _minDoorLeaveLength, _maxDoorLeaveLength);
            CheckControlValue(DoorLeaveHight_comboBox, _minDoorLeaveHight, _maxDoorLeaveHight);
            CheckControlValue(DoorTransom_comboBox, _minDoorTransomHight, _maxDoorTransomHight);

            ReCalcDoorSizes();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private async void CheckControlValue(System.Windows.Forms.Control control, int min, int max)
        {
            await Task.Delay(1000);

            int value = GetValueFromBox(control);

            if (value > max)
                control.Text = max.ToString();
            if (value < min && value != 0)
                control.Text = min.ToString();
        }

        private void JustUpdateDataAndGrid(object sender, EventArgs e)
        {
            UpdateDoorFields();
            UpdatePropertyGrid();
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
                SecondDoorLeave_comboBox.Visible = false;
                DoorLeavesSum_comboBox.Visible = false;
                DoorOpensToLeft_checkBox.Visible = true;
            }
            else
            {
                plus_label.Visible = true;
                RightDoorLeave_label.Visible = true;
                equals_label.Visible = true;
                DoorLeavesSum_label.Visible = true;
                SecondDoorLeave_comboBox.Visible = true;
                DoorLeavesSum_comboBox.Visible = true;
                DoorOpensToLeft_checkBox.Visible = false;
            }
        }


        private async void ReCalcDoorSizes()
        {
            await Task.Delay(1000);

            RoundValueInComboBox(FirstDoorLeave_comboBox);
            RoundValueInComboBox(SecondDoorLeave_comboBox);
            RoundValueInComboBox(DoorLeaveHight_comboBox);
            RoundValueInComboBox(DoorTransom_comboBox);

            int firstLeave = int.Parse(FirstDoorLeave_comboBox.Text);
            int secondLeave = int.Parse(SecondDoorLeave_comboBox.Text);

            DoorLeavesSum_comboBox.Text = (firstLeave + secondLeave).ToString();
            DoorLeavesSum_comboBox.Refresh();
        }

        private void RoundValueInComboBox(ComboBox control)
        {
            DefineCombobox define = ComboboxesDict[control];
            int start = define.Start;
            int finish = define.Finish;
            int step = define.Step;

            double value = GetValueFromBox(control);

            if (String.IsNullOrEmpty(control.Text) || !control.Text.All(char.IsDigit) || value < start)
            control.Text = start.ToString();

            if ( value > finish) control.Text = finish.ToString();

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
            if(oneDoorLeave_radioButton.Checked)
            _doors[DoorTypeCmBoxSelectedIndex].SetFamily(_oneLeaveDoor);
            else _doors[DoorTypeCmBoxSelectedIndex].SetFamily(_twoLeaveDoor);

            _doors[DoorTypeCmBoxSelectedIndex].SetLeave1Length(GetValueFromBox(FirstDoorLeave_comboBox));
            _doors[DoorTypeCmBoxSelectedIndex].SetLeave1Hight(GetValueFromBox(DoorLeaveHight_comboBox));

            _doors[DoorTypeCmBoxSelectedIndex].SetTransomHight(GetValueFromBox(DoorTransom_comboBox));
            _doors[DoorTypeCmBoxSelectedIndex].SetDoorsill(Doorsill_checkBox.Checked);

            if (twoDoorLeave_radioButton.Checked)
            {
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Length(GetValueFromBox(SecondDoorLeave_comboBox));
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Hight(GetValueFromBox(DoorLeaveHight_comboBox));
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


    public class DefineCombobox
    {
        private System.Windows.Forms.Control _control;
        public int Start = 0;
        public int Finish = 1000;
        public int Step = 5;

        public DefineCombobox(ComboBox control, int start, int finish, int step)
        {
            Start = start;
            Finish = finish;
            Step = step;

            _control = control;
            control.DataSource = CreateList(start, finish, step);            
            NewDoorTypeForm.ComboboxesDict.Add(control, this);
        }

        private static List<int> CreateList(int start, int finish, int step)
        {
            List<int> list = new List<int>();
            for (int i = start; i <= finish; i += step)
            {
                list.Add(i);
            }
            return list;
        }
    }
}
