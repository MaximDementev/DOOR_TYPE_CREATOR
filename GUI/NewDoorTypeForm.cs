using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace DOOR_TYPE_CREATOR
{

    public partial class NewDoorTypeForm : System.Windows.Forms.Form
    {

        #region Private Fields

        private Config _config;

        private NewSymbolCommand_EventHandler _newSymbolCommand_EventHandler;
        private LoadFamilyCommand_EventHandler _loadFamilyCommand_eventHandler;
        private Document _doc;

        private string _oneLeaveDoorName;
        private string _twoLeaveDoorName;
        private string _symbolNameConstructor;

        private Family _oneLeaveDoor;
        private Family _twoLeaveDoor;

        //типы дверей
        private static IDoor[] _doors;
        private int _doorTypeCmBoxSelectedIndex;

        #region ComboBoxes 

        private static int _minDoorTransomHight;
        private static int _maxDoorTransomHight;
        private static int _doorTransomHightStep;

        private static int _minOneDoorLeaveLength;
        private static int _minDoorLeaveLength;
        private static int _maxDoorLeaveLength;
        private static int _doorLeaveLengthStep;

        private static int _minSteelDoorLeaveHight;
        private static int _maxSteelDoorLeaveHight;
        private static int _steelDoorLeaveHightStep;

        private static int _minWoodDoorLeaveHight;
        private static int _maxWoodDoorLeaveHight;
        private static int _woodDoorLeaveHightStep;

        private static int _minAlumDoorLeaveHight;
        private static int _maxAlumDoorLeaveHight;
        private static int _alumDoorLeaveHightStep;

        private static int _minPVCDoorLeaveHight;
        private static int _maxPVCDoorLeaveHight;
        private static int _PVCDoorLeaveHightStep;



        DefineCombobox _define_FirstDoorLeave_comboBox;
        DefineCombobox _define_SecondDoorLeave_comboBox;
        DefineCombobox _define_DoorLeaveHight_comboBox;
        DefineCombobox _define_DoorTransom_comboBox;
        #endregion

        #endregion
        public bool FormCanBeShowed = true;

        #region Constructor
        public NewDoorTypeForm(Document doc, NewSymbolCommand_EventHandler newSymbolCommand_eventHandler, LoadFamilyCommand_EventHandler loadFamilyCommand_eventHandler, Config config)
        {
            _config = config;
            _doc = doc;
            _newSymbolCommand_EventHandler = newSymbolCommand_eventHandler;
            _loadFamilyCommand_eventHandler = loadFamilyCommand_eventHandler;
            this.KeyPreview = true;

            InitPrivateFields();
            InitializeComponent();

            InitControls();
            FindDoorFamilies();
            InitEvents();

            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void InitPrivateFields()
        {
            _doors =
                [
                new SteelDoor(_config),
                new WoodDoor(_config),
                new AlumDoor(_config),
                new PVCDoor(_config),
                new Steel_FireResistDoor_GOST(_config),
                new Steel_FireResistDoor_Individual(_config),
                new Alum_FireResistDoor_Individual(_config),
                ];
            _doorTypeCmBoxSelectedIndex = _config.DoorTypeCmBoxSelectedIndex;

            _oneLeaveDoorName = _config.OneLeaveDoorName;
            _twoLeaveDoorName = _config.TwoLeaveDoorName;
            _symbolNameConstructor = _config.SymbolNameConstructor;
            _minDoorTransomHight = _config.MinDoorTransomHight;

            _minDoorTransomHight = _config.MinDoorTransomHight;
            _maxDoorTransomHight = _config.MaxDoorTransomHight;
            _doorTransomHightStep = _config.DoorTransomHightStep;

            _minOneDoorLeaveLength = _config.MinOneDoorLeaveLength;
            _minDoorLeaveLength = _config.MinDoorLeaveLength;
            _maxDoorLeaveLength = _config.MaxDoorLeaveLength;
            _doorLeaveLengthStep = _config.DoorLeaveLengthStep;

            _minSteelDoorLeaveHight = _config.MinSteelDoorLeaveHight;
            _maxSteelDoorLeaveHight = _config.MaxSteelDoorLeaveHight;
            _steelDoorLeaveHightStep = _config.SteelDoorLeaveHightStep;

            _minWoodDoorLeaveHight = _config.MinWoodDoorLeaveHight;
            _maxWoodDoorLeaveHight = _config.MaxWoodDoorLeaveHight;
            _woodDoorLeaveHightStep = _config.WoodDoorLeaveHightStep;

            _minAlumDoorLeaveHight = _config.MinAlumDoorLeaveHight;
            _maxAlumDoorLeaveHight = _config.MaxAlumDoorLeaveHight;
            _alumDoorLeaveHightStep = _config.AlumDoorLeaveHightStep;

            _minPVCDoorLeaveHight = _config.MinPVCDoorLeaveHight;
            _maxPVCDoorLeaveHight = _config.MinPVCDoorLeaveHight;
            _PVCDoorLeaveHightStep = _config.PVCDoorLeaveHightStep;
        }
        private void InitControls()
        {

            #region ComboBoxes

            DoorType_comboBox.DataSource = Enum.GetValues(typeof(DoorType));
            DoorType_comboBox.SelectedIndex = _doorTypeCmBoxSelectedIndex;
            DoorType_comboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            DoorTransomType_comboBox.DataSource = Enum.GetValues(typeof(TransomType));
            DoorTransomType_comboBox.DropDownStyle = ComboBoxStyle.DropDownList;


            DoorOpensDirection_comboBox.DataSource = new List<string> { "налево", "направо" };
            DoorOpensDirection_comboBox.DropDownStyle = ComboBoxStyle.DropDownList;


            _define_FirstDoorLeave_comboBox = new DefineCombobox
                (FirstDoorLeave_comboBox, _minOneDoorLeaveLength, _maxDoorLeaveLength, _doorLeaveLengthStep);
            _define_SecondDoorLeave_comboBox = new DefineCombobox
                (SecondDoorLeave_comboBox, _minDoorLeaveLength, _maxDoorLeaveLength, _doorLeaveLengthStep);
            _define_DoorLeaveHight_comboBox = new DefineCombobox
                (DoorLeaveHight_comboBox, _minSteelDoorLeaveHight, _maxSteelDoorLeaveHight, _steelDoorLeaveHightStep);
            _define_DoorTransom_comboBox = new DefineCombobox
                (DoorTransom_comboBox, _minDoorTransomHight, _maxDoorTransomHight, _doorTransomHightStep);
            #endregion

            #region ControlSize
            DoorType_comboBox.DropDownWidth = _config.DoorType_comboBox_DropDownWidth;

            NewType_button.Text = $"Создать новый тип";
            SymbolNameDefine_richTextBox1.Visible = false;
            SymbolNameDefine_richTextBox1.Text = _symbolNameConstructor;

            LeftDoorLeave_label.Text = "Полотно";
            oneDoorLeave_radioButton.Checked = true;
            DoorType_comboBox.Visible = true;
            twoDoorLeave_radioButton.Checked = false;
            plus_label.Visible = false;
            RightDoorLeave_label.Visible = false;
            equals_label.Visible = false;
            DoorLeavesSum_label.Visible = false;
            SecondDoorLeave_comboBox.Visible = false;
            DoorLeavesSum_comboBox.Visible = false;

            DoorTransom_label.Visible = false;
            DoorTransom_comboBox.Visible = false;

            FirstDoorLeave_comboBox.Text = _config.FirstDoorLeave_comboBox_Text;
            SecondDoorLeave_comboBox.Text = _config.SecondDoorLeave_comboBox_Text;
            DoorLeaveHight_comboBox.Text = _config.DoorLeaveHight_comboBox_Text;
            DoorTransom_comboBox.Text = _config.DoorTransom_comboBox_Text;
            #endregion
        }
        private void FindDoorFamilies()
        {
            List<Family> doors = new FilteredElementCollector(_doc)
                .OfClass(typeof(Family))
                .Cast<Family>()
                .Where(f => f.FamilyCategory != null && f.FamilyCategory.Id.IntegerValue == (int)BuiltInCategory.OST_Doors)
                .ToList();

            if (doors.Count == 0)
                return;

            List<string> doorsToLoadList = new List<string>();            
            try
            {
                _oneLeaveDoor = doors.FirstOrDefault(f => f.Name == _oneLeaveDoorName);
                if (_oneLeaveDoor == null) doorsToLoadList.Add(_config.OneLeaveDoorFamilyPath);

                _twoLeaveDoor = doors.FirstOrDefault(f => f.Name == _twoLeaveDoorName);
                if (_twoLeaveDoor == null) doorsToLoadList.Add(_config.TwoLeaveDoorFamilyPath);

                LoadFamilies(doorsToLoadList);
            }
            catch { }
        }
        private void LoadFamilies(List<string> doorsToLoadList)
        {
            if (doorsToLoadList.Count == 0) return;

            string familyNames = string.Empty;
            foreach (var path in doorsToLoadList)
            {
                familyNames += $"{Path.GetFileNameWithoutExtension(path)}\n";
            }

            try
            {
                if (NewDialogWindow($"\nВ документе на найдены семейства: {familyNames}") == TaskDialogResult.Yes)
                    _loadFamilyCommand_eventHandler.Raise(_doc, doorsToLoadList);
                else FormCanBeShowed = false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось загрузить семейства {familyNames}\n{ex.Message}");
            }
        }
        private TaskDialogResult NewDialogWindow(string ErrorMessage)
        {
            TaskDialog Dialog = new TaskDialog("Внимание");
            Dialog.MainInstruction = ErrorMessage;

            Dialog.MainInstruction += "\nЗагрузить?";
            Dialog.CommonButtons = TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No;
            Dialog.DefaultButton = TaskDialogResult.Yes;

            return Dialog.Show();
        }
        private void InitEvents()
        {
            DoorType_comboBox.SelectedIndexChanged += DoorType_comboBox_changed;

            oneDoorLeave_radioButton.CheckedChanged += OneDoorLeave_radioButton_changed;
            DoorOpensDirection_comboBox.TextChanged += JustUpdateDataAndGrid;

            FirstDoorLeave_comboBox.TextChanged += DoorLeaveLength_changed;
            SecondDoorLeave_comboBox.TextChanged += DoorLeaveLength_changed;
            DoorLeaveHight_comboBox.TextChanged += DoorLeaveHight_changed;
            DoorTransom_comboBox.TextChanged += DoorTransomSize_changed;
            DoorTransomType_comboBox.TextChanged += DoorTransomSize_changed;
        }

        #endregion

        //--------------------- buttons --------------------- 

        private void NewSymbol_button_Click(object sender, EventArgs e)
        {
            NewSymbol();
        }

        private void NewSymbol()
        {
            _newSymbolCommand_EventHandler?.Raise(_doors[_doorTypeCmBoxSelectedIndex], this);
        }

        //--------------------- eventsMethods --------------------- 

        private void DoorType_comboBox_changed(object sender, EventArgs e)
        {
            _doorTypeCmBoxSelectedIndex = DoorType_comboBox.SelectedIndex;

            switch (_doorTypeCmBoxSelectedIndex)
            {
                case 0:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minSteelDoorLeaveHight, _maxSteelDoorLeaveHight, _steelDoorLeaveHightStep);
                        break;
                    }
                case 1:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minWoodDoorLeaveHight, _maxWoodDoorLeaveHight, _woodDoorLeaveHightStep);
                        break;
                    }
                case 2:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minAlumDoorLeaveHight, _maxAlumDoorLeaveHight, _alumDoorLeaveHightStep);
                        break;
                    }
                case 3:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minPVCDoorLeaveHight, _maxPVCDoorLeaveHight, _PVCDoorLeaveHightStep);
                        break;
                    }
                case 4:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minSteelDoorLeaveHight, _maxSteelDoorLeaveHight, _steelDoorLeaveHightStep);
                        break;
                    }
                case 5:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minSteelDoorLeaveHight, _maxSteelDoorLeaveHight, _steelDoorLeaveHightStep);
                        break;
                    }
                case 6:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minAlumDoorLeaveHight, _maxAlumDoorLeaveHight, _alumDoorLeaveHightStep);
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void OneDoorLeave_radioButton_changed(object sender, EventArgs e)
        {
            if (oneDoorLeave_radioButton.Checked)
            {
                LeftDoorLeave_label.Text = "Полотно";
                _define_FirstDoorLeave_comboBox.UpdateComboboxDataSourse(_minOneDoorLeaveLength);
            }
            if (!oneDoorLeave_radioButton.Checked)
            {
                LeftDoorLeave_label.Text = "Левое полотно";
                _define_FirstDoorLeave_comboBox.UpdateComboboxDataSourse(_minDoorLeaveLength);
            }

            DoorLeavesNumberRefresh_Visible();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }


        private void DoorLeaveLength_changed(object sender, EventArgs e)
        {
            ReCalcDoorSizes();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void DoorLeaveHight_changed(object sender, EventArgs e)
        {
            CheckControlValue(_define_DoorLeaveHight_comboBox);

            ReCalcDoorSizes();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void DoorTransomSize_changed(object sender, EventArgs e)
        {
            DoorTransomRefresh_Visible();

            if (DoorTransomType_comboBox.SelectedIndex != 0)
                CheckControlValue(_define_DoorTransom_comboBox);

            ReCalcDoorSizes();
            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private async void CheckControlValue(DefineCombobox defineCombobox)
        {
            await Task.Delay(1000);
            int min = defineCombobox.Start;
            int max = defineCombobox.Finish;
            System.Windows.Forms.ComboBox control = defineCombobox.ComboBox;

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

        private void NewType_button_MouseEnter(object sender, EventArgs e)
        {
            SymbolNameDefine_richTextBox1.Visible = true;
            this.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.F2)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = _config.SymbolNameDefine_richTextBox1_URL, 
                        UseShellExecute = true
                    });
                }
            };
        }

        private void NewType_button_MouseLeave(object sender, EventArgs e)
        {
            SymbolNameDefine_richTextBox1.Visible = false;
        }

        // private eventsMethods

        private void DoorLeavesNumberRefresh_Visible()
        {
            if (oneDoorLeave_radioButton.Checked)
            {
                plus_label.Visible = false;
                RightDoorLeave_label.Visible = false;
                equals_label.Visible = false;
                DoorLeavesSum_label.Visible = false;
                SecondDoorLeave_comboBox.Visible = false;
                DoorLeavesSum_comboBox.Visible = false;
                DoorOpensDirection_label.Visible = true;
                DoorOpensDirection_comboBox.Visible = true;
            }
            else
            {
                plus_label.Visible = true;
                RightDoorLeave_label.Visible = true;
                equals_label.Visible = true;
                DoorLeavesSum_label.Visible = true;
                SecondDoorLeave_comboBox.Visible = true;
                DoorLeavesSum_comboBox.Visible = true;
                DoorOpensDirection_label.Visible = false;
                DoorOpensDirection_comboBox.Visible = false;
            }
        }

        private void DoorTransomRefresh_Visible()
        {
            if (DoorTransomType_comboBox.SelectedIndex != 0)
            {
                DoorTransom_label.Visible = true;
                DoorTransom_comboBox.Visible = true;
            }
            else
            {
                DoorTransom_label.Visible = false;
                DoorTransom_comboBox.Visible = false;
            }
        }

        private async void ReCalcDoorSizes()
        {
            await Task.Delay(1000);

            RoundValueInComboBox(_define_FirstDoorLeave_comboBox);
            RoundValueInComboBox(_define_SecondDoorLeave_comboBox);
            RoundValueInComboBox(_define_DoorLeaveHight_comboBox);
            RoundValueInComboBox(_define_DoorTransom_comboBox);

            int firstLeave = int.Parse(FirstDoorLeave_comboBox.Text);
            int secondLeave = int.Parse(SecondDoorLeave_comboBox.Text);

            DoorLeavesSum_comboBox.Text = (firstLeave + secondLeave).ToString();
            DoorLeavesSum_comboBox.Refresh();
        }

        private void RoundValueInComboBox(DefineCombobox define)
        {
            System.Windows.Forms.ComboBox control = define.ComboBox;
            int start = define.Start;
            int finish = define.Finish;
            int step = define.Step;

            double value = GetValueFromBox(control);

            if (String.IsNullOrEmpty(control.Text) || !control.Text.All(char.IsDigit) || value < start || value == start)
            {
                control.Text = start.ToString();
                control.Refresh();
                return;
            }

            if (value > finish || value == finish) 
            { 
                control.Text = finish.ToString();
                control.Refresh();
                return;
            }

            double difference = Math.Floor((value - start) / step) * step;
            double newValue = start + difference;
                        
            control.Text = newValue.ToString();
            control.Refresh();
        }

        public int GetValueFromBox(System.Windows.Forms.Control control)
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
            //длина и высота первого полотна
            _doors[_doorTypeCmBoxSelectedIndex].SetLeave1Length(GetValueFromBox(FirstDoorLeave_comboBox));
            _doors[_doorTypeCmBoxSelectedIndex].SetLeave1Hight(GetValueFromBox(DoorLeaveHight_comboBox));

            //длина и высота второго полотна
            if (twoDoorLeave_radioButton.Checked)
            {
                _doors[_doorTypeCmBoxSelectedIndex].SetFamily(_twoLeaveDoor);
                _doors[_doorTypeCmBoxSelectedIndex].SetLeave2Length(GetValueFromBox(SecondDoorLeave_comboBox));
                _doors[_doorTypeCmBoxSelectedIndex].SetLeave2Hight(GetValueFromBox(DoorLeaveHight_comboBox));

            }
            else
            {
                _doors[_doorTypeCmBoxSelectedIndex].SetFamily(_oneLeaveDoor);
                _doors[_doorTypeCmBoxSelectedIndex].SetLeave2Length(0);
                _doors[_doorTypeCmBoxSelectedIndex].SetLeave2Hight(0);

                _doors[_doorTypeCmBoxSelectedIndex].SetOpensToLeft(DoorOpensDirection_comboBox.Text == "налево");
            }
            //высота фрамуги
            if (DoorTransomType_comboBox.SelectedIndex != 0) _doors[_doorTypeCmBoxSelectedIndex].SetTransomHight(GetValueFromBox(DoorTransom_comboBox));
            else _doors[_doorTypeCmBoxSelectedIndex].SetTransomHight(0);
            _doors[_doorTypeCmBoxSelectedIndex].SetTransomType(DoorTransomType_comboBox.Text);

        }

        private void UpdatePropertyGrid()
        {
            try
            {
                Door_propertyGrid.SelectedObject = null;
            }
            catch { }
            
            Door_propertyGrid.SelectedObject = _doors[_doorTypeCmBoxSelectedIndex];
            Door_propertyGrid.Refresh();
        }
    }


    public class DefineCombobox
    {
        public System.Windows.Forms.ComboBox ComboBox;
        public int Start = 0;
        public int Finish = 1000;
        public int Step = 5;
        public List<int> ComboboxValuesList;

        public DefineCombobox(System.Windows.Forms.ComboBox control, int start, int finish, int step)
        {
            Start = start;
            Finish = finish;
            Step = step;

            ComboBox = control;
            ComboboxValuesList = CreateList(Start, Finish, Step);
            control.DataSource = ComboboxValuesList;            
        }

        public void UpdateComboboxDataSourse(int updateStart)
        {
            Start = updateStart;
            ComboBox.DataSource = CreateList(Start, Finish, Step);
        }

        public void UpdateComboboxDataSourse(int updateStart, int updateFinish)
        {
            Start = updateStart;
            Finish = updateFinish;
            ComboBox.DataSource = CreateList(Start, Finish, Step);
        }
        public void UpdateComboboxDataSourse(int updateStart, int updateFinish, int updateStep)
        {
            Start = updateStart;
            Finish = updateFinish;
            Step = updateStep;
            ComboBox.DataSource = CreateList(Start, Finish, Step);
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
