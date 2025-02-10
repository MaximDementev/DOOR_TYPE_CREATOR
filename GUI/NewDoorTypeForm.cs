using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        private NewSymbolCommand_EventHandler _newSymbolCommand_EventHandler;
        private Document _doc;

        private string _oneLeaveDoorName = "KRGP_Дверь_Однопольная";
        private string _twoLeaveDoorName = "KRGP_Дверь_Двупольная";
        private string _transomName = "KRGP_Фрамуга";
        private string _leaveName = "KRGP_Полотно";

        private string _symbolNameConstructor = "<Поле1>_<Поле2>_<Поле3>_<Поле4>_<Поле5>_<Поле6>_<Поле7>\r\n" +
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
        private Family _oneLeaveDoor;
        private Family _twoLeaveDoor;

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


        #region ComboBoxes 

        private static int _minDoorTransomHight = 200;
        private static int _maxDoorTransomHight = 600;
        private static int _DoorTransomHightStep = 50;

        private static int _minOneDoorLeaveLength = 500;
        private static int _minDoorLeaveLength = 300;
        private static int _maxDoorLeaveLength = 1000;
        private static int _doorLeaveLengthStep = 100;

        private static int _minSteelDoorLeaveHight = 2050;
        private static int _maxSteelDoorLeaveHight = 2350;
        private static int _SteelDoorLeaveHightStep = 300;

        private static int _minWoodDoorLeaveHight = 2040;
        private static int _maxWoodDoorLeaveHight = 2340;
        private static int _WoodDoorLeaveHightStep = 300;

        private static int _minAlumDoorLeaveHight = 2020;
        private static int _maxAlumDoorLeaveHight = 2320;
        private static int _AlumDoorLeaveHightStep = 300;

        private static int _minPVCDoorLeaveHight = 2030;
        private static int _maxPVCDoorLeaveHight = 2330;
        private static int _PVCDoorLeaveHightStep = 300;



        DefineCombobox _define_FirstDoorLeave_comboBox;
        DefineCombobox _define_SecondDoorLeave_comboBox;
        DefineCombobox _define_DoorLeavesSum_comboBox;
        DefineCombobox _define_DoorLeaveHight_comboBox;
        DefineCombobox _define_DoorTransom_comboBox;

        #endregion

        
        #endregion

        #region Constructor
        public NewDoorTypeForm(Document doc, NewSymbolCommand_EventHandler newSymbolCommand_eventHandler)
        {
            //this.TopMost = true;
            this.KeyPreview = true;
            InitializeComponent();

            _doc = doc;
            _newSymbolCommand_EventHandler = newSymbolCommand_eventHandler;

            FindDoorFamilies();
            InitControls();
            InitEvents();

            UpdateDoorFields();
            UpdatePropertyGrid();
        }

        private void InitControls()
        {

            #region ComboBoxes

            DoorType_comboBox.DataSource = Enum.GetValues(typeof(DoorType));
            DoorType_comboBox.SelectedIndex = DoorTypeCmBoxSelectedIndex;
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
                (DoorLeaveHight_comboBox, _minSteelDoorLeaveHight, _maxSteelDoorLeaveHight, _SteelDoorLeaveHightStep );
            _define_DoorTransom_comboBox = new DefineCombobox
                (DoorTransom_comboBox, _minDoorTransomHight, _maxDoorTransomHight, _DoorTransomHightStep);
            #endregion


            #region ControlSize
            DoorType_comboBox.DropDownWidth = 400;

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

            FirstDoorLeave_comboBox.Text = "800";
            SecondDoorLeave_comboBox.Text = "800";
            DoorLeavesSum_comboBox.Text = "1600";
            DoorLeaveHight_comboBox.Text = "2200";
            DoorTransom_comboBox.Text = "0";
            #endregion
        }
        private void FindDoorFamilies()
        {
            List<Family> doors = new FilteredElementCollector(_doc)
                .OfClass(typeof(Family))
                .Cast<Family>()
                .Where(f => f.FamilyCategory != null && f.FamilyCategory.Id.IntegerValue == (int)BuiltInCategory.OST_Doors)
                .ToList();

            if (doors.Count == 0) throw new Exception("Не найдены нужные семейства");

            string ErrorMessage = "";
            _oneLeaveDoor = doors.FirstOrDefault(f => f.Name == _oneLeaveDoorName);
            if (_oneLeaveDoor == null) ErrorMessage += $"\nВ документе на найдено семейство \"{_oneLeaveDoorName}\"";
            _twoLeaveDoor = doors.FirstOrDefault(f => f.Name == _twoLeaveDoorName);
            if (_twoLeaveDoor == null) ErrorMessage += $"\nВ документе на найдено семейство \"{_twoLeaveDoorName}\"";

            if (ErrorMessage != "") throw new Exception(ErrorMessage);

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
            _newSymbolCommand_EventHandler?.Raise(_doors[DoorTypeCmBoxSelectedIndex], this);
        }

        //--------------------- eventsMethods --------------------- 

        private void DoorType_comboBox_changed(object sender, EventArgs e)
        {
            DoorTypeCmBoxSelectedIndex = DoorType_comboBox.SelectedIndex;

            switch (DoorTypeCmBoxSelectedIndex)
            {
                case 0:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minSteelDoorLeaveHight, _maxSteelDoorLeaveHight, _SteelDoorLeaveHightStep);
                        break;
                    }
                case 1:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minWoodDoorLeaveHight, _maxWoodDoorLeaveHight, _WoodDoorLeaveHightStep);
                        break;
                    }
                case 2:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minAlumDoorLeaveHight, _maxAlumDoorLeaveHight, _AlumDoorLeaveHightStep);
                        break;
                    }
                case 3:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minPVCDoorLeaveHight, _maxPVCDoorLeaveHight, _PVCDoorLeaveHightStep);
                        break;
                    }
                case 4:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minSteelDoorLeaveHight, _maxSteelDoorLeaveHight, _SteelDoorLeaveHightStep);
                        break;
                    }
                case 5:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minSteelDoorLeaveHight, _maxSteelDoorLeaveHight, _SteelDoorLeaveHightStep);
                        break;
                    }
                case 6:
                    {
                        _define_DoorLeaveHight_comboBox.UpdateComboboxDataSourse(_minAlumDoorLeaveHight, _maxAlumDoorLeaveHight, _AlumDoorLeaveHightStep);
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
                        FileName = "https://example.com", // Замените на нужный URL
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
            _doors[DoorTypeCmBoxSelectedIndex].SetLeave1Length(GetValueFromBox(FirstDoorLeave_comboBox));
            _doors[DoorTypeCmBoxSelectedIndex].SetLeave1Hight(GetValueFromBox(DoorLeaveHight_comboBox));

            //длина и высота второго полотна
            if (twoDoorLeave_radioButton.Checked)
            {
                _doors[DoorTypeCmBoxSelectedIndex].SetFamily(_twoLeaveDoor);
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Length(GetValueFromBox(SecondDoorLeave_comboBox));
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Hight(GetValueFromBox(DoorLeaveHight_comboBox));

            }
            else
            {
                _doors[DoorTypeCmBoxSelectedIndex].SetFamily(_oneLeaveDoor);

                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Length(0);
                _doors[DoorTypeCmBoxSelectedIndex].SetLeave2Hight(0);

                _doors[DoorTypeCmBoxSelectedIndex].SetOpensToLeft(DoorOpensDirection_comboBox.Text == "налево");
            }
            //высота фрамуги
            if (DoorTransomType_comboBox.SelectedIndex != 0) _doors[DoorTypeCmBoxSelectedIndex].SetTransomHight(GetValueFromBox(DoorTransom_comboBox));
            else _doors[DoorTypeCmBoxSelectedIndex].SetTransomHight(0);
            _doors[DoorTypeCmBoxSelectedIndex].SetTransomType(DoorTransomType_comboBox.Text);

        }

        private void UpdatePropertyGrid()
        {
            try
            {
                Door_propertyGrid.SelectedObject = null;
            }
            catch { }
            
            Door_propertyGrid.SelectedObject = _doors[DoorTypeCmBoxSelectedIndex];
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
