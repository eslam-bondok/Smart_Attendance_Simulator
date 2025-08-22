using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_6
{
    public partial class SmartAttendanceSimulator : Form
    {
        SystemChart SysChart;

        bool _Loading = true;
        public SmartAttendanceSimulator()
        {
            InitializeComponent();
        }

        private string GetGenderString()
        {
            if (rbMale.Checked)
                return "Male";
            else
                return "Female";
        }

        private void InitializeControlsWithValues()
        {
            cbChartType.SelectedIndex = 0;
            cbDate.SelectedIndex = 0;
            cbInfo.SelectedIndex = 0;
            cbSpecificDate.SelectedIndex = 0;
            txtRecords.Text = "9";
            SysChart = new SystemChart(this.chart1);
        }

        private void DisplayResult(Employee.enSaveResult Result)
        {
            switch (Result)
            {
                case Employee.enSaveResult.SaveSucceeded:
                    Project.DisplayMessage("Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    break;

                case Employee.enSaveResult.SaveFailedEmployeeExists:
                    Project.DisplayMessage("This Employee Already Exists", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                Employee NewEmployee = new Employee(Convert.ToInt32(txtID.Text), txtFirstName.Text,
                    txtLastName.Text, txtEmail.Text, txtPhone.Text, GetGenderString(), txtTitle.Text, Convert.ToSingle(txtSalary.Text),
                    dtpBirthDate.Value, 0, Employee.enMode.enCreateMode);

                Employee.enSaveResult SaveResult = NewEmployee.Save();

                DisplayResult(SaveResult);
            }
            catch
            {
                Project.DisplayMessage("Please Enter Valid Information", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadData();
            InitializeControlsWithValues();
            LoadSystemChart();
        }

        private void UpdateFullName_TextChanged(object sender, EventArgs e)
        {
            txtFullName.Text = $"{txtFirstName.Text} {txtLastName.Text}";
        }

        private void Clear()
        {
            lvEmployees.Items.Clear();
            cbDate.Items.Clear();
            cbSpecificDate.Items.Clear();
        }

        private void LoadDates()
        {
            cbDate.Items.Add(DateTime.Now.ToString("MM-dd-yyyy"));
            cbSpecificDate.Items.Add(DateTime.Now.ToString("MM-dd-yyyy"));

            Project.FillComboBox(cbDate, Project.DatesFile);
            Project.FillComboBox(cbSpecificDate, Project.DatesFile);

            cbSpecificDate.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            List<Employee> Employees = Employee.GetAllEmployees();

            Project.FillListView(this.lvEmployees, Employees);
        }

        private void LoadData()
        {
            Clear();
            LoadEmployees();
            LoadDates();
        }

        private void LoadSystemChart()
        {
            if (cbInfo.Text == "")
                return;

            if (cbSpecificDate.Enabled && cbSpecificDate.Text != "")
                Project.UpdateChart(cbInfo.SelectedItem.ToString(), SysChart, cbSpecificDate.SelectedItem.ToString());
            else
                Project.UpdateChart(cbInfo.SelectedItem.ToString(), SysChart);

            txtRecords.Text = SysChart.NumberOfChartRecords.ToString();
        }

        private void SmartAttendanceSimulator_Load(object sender, EventArgs e)
        {
            Project.CreateSystemFiles();
            LoadData();
            _Loading = true;
            InitializeControlsWithValues();
            _Loading = false;
            LoadSystemChart();
        }

        private void chkCustomDate_CheckedChanged(object sender, EventArgs e)
        {
            if(chkCustomDate.Checked)
            {
                txtCustomDate.Enabled = true;
                btnSave.Enabled = false;
            }
            else
            {
                txtCustomDate.Enabled = false;
                btnSave.Enabled = true;
            }
        }

        private void txtCustomDate_TextChanged(object sender, EventArgs e)
        {
            if (txtCustomDate.MaskFull)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
        }

        private void SaveToFiles(string FileName)
        {
            Project.AddDateRecordToFile(Project.DatesFilePaths, FileName, true);
            Project.AddDateRecordToFile(Project.DatesFile, FileName.Substring(3, FileName.Length - 7));
            Project.CreateFile(FileName);
            Project.SaveToFile(lvEmployees, FileName); 
        }

        private string GetSelectedDatesFileName()
        {
            if (chkCustomDate.Checked)
                return Project.GetDateFileName(txtCustomDate.Text);
            else
                return Project.GetDateFileName(cbDate.SelectedItem.ToString());
        }

        private void UpdateEmployees()
        {
            Project.UpdateEmployees(lvEmployees);
        }

        private void Save()
        {
            SaveToFiles(GetSelectedDatesFileName());

            UpdateEmployees();

            LoadData();

            LoadSystemChart();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
            InitializeControlsWithValues();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvEmployees.SelectedItems.Count == 0)
                return;

            Project.DeleteEmployee(Convert.ToInt32(lvEmployees.SelectedItems[0].SubItems[0].Text));
            LoadData();
        }

        private void lvEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnDelete.Enabled = true;
        }

        private void CheckSpecificDate()
        {
            if (cbInfo.SelectedIndex == 2)
            {
                cbSpecificDate.Enabled = true;

                if(cbSpecificDate.Items.Count != 0)
                    cbSpecificDate.SelectedIndex = 0;
            }
            else
                cbSpecificDate.Enabled = false;
        }

        private void cbInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_Loading)
                return;

            CheckSpecificDate();
            LoadSystemChart();
        }

        private void cbChartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_Loading)
                return;

            Project.ChangeChartType(cbChartType.SelectedItem.ToString(), SysChart);
        }

        private void txtRecords_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                Project.ChangeChartRecords(Convert.ToInt32(txtRecords.Text), SysChart);
                LoadSystemChart();
            }
        }

        private void cbSpecificDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_Loading)
                return;

            LoadSystemChart();
        }
    }
}