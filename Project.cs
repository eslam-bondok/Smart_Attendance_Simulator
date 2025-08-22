using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;
using System.IO;

namespace Project_6
{
    static class Project
    {
        public static string EmployeesFile = @"D:\EmployeesFile.txt";
        public static string DatesFile = @"D:\DatesFile.txt";
        public static string DatesFilePaths = @"D:\DatesFilePaths.txt";
        

        private static void _AddEmployeetoListView(ListView listview, Employee employee)
        {
            ListViewItem Item = new ListViewItem(employee.ID.ToString());

            Item.SubItems.Add(employee.FirstName);
            Item.SubItems.Add(employee.LastName);
            Item.SubItems.Add(employee.Email);
            Item.SubItems.Add(employee.Phone);
            Item.SubItems.Add(employee.Gender);
            Item.SubItems.Add(employee.Title);
            Item.SubItems.Add(employee.Salary.ToString());
            Item.SubItems.Add(employee.WorkingHours.ToString());

            Item.ImageIndex = 5;
            
            listview.Items.Add(Item);
        }
        public static void FillListView(ListView listview, List<Employee> Employees)
        {
            foreach (Employee employee in Employees)
            {
                _AddEmployeetoListView(listview, employee);
            }
        }

        public static void FillComboBox(ComboBox combobox, string FilePath)
        {
            foreach (string Line in File.ReadLines(FilePath))
            {
                combobox.Items.Add(Line);
            }
        }

        public static void DisplayMessage(string Text, string Title, MessageBoxButtons Buttons, MessageBoxIcon Icon)
        {
            MessageBox.Show(Text, Title, Buttons, Icon);
        }

        public static void CreateSystemFiles()
        {
            if (!File.Exists(EmployeesFile))
                File.WriteAllText(EmployeesFile, "");

            if (!File.Exists(DatesFile))
                File.WriteAllText(DatesFile, "");

            if (!File.Exists(DatesFilePaths))
                File.WriteAllText(DatesFilePaths, "");
        }

        public static void CreateFile(string FilePath)
        {
            File.WriteAllText(FilePath, "");
        }

        private static string _ConvertRecordToLine(ListViewItem Item)
        {
            string Line = "";

            Line += Item.SubItems[0].Text + "|";
            Line += Item.SubItems[1].Text + "|";
            Line += Item.SubItems[2].Text + "|";
            Line += Item.SubItems[3].Text + "|";
            Line += Item.SubItems[4].Text + "|";
            Line += Item.SubItems[5].Text + "|";
            Line += Item.SubItems[6].Text + "|";
            Line += Item.SubItems[7].Text + "|";
            Line += Item.SubItems[8].Text + "\n";

            return Line;
        }

        private static void _EditWorkingHours(ListViewItem Item)
        {
            if (Item.Checked)
                Item.SubItems[8].Text = "8";
            else
                Item.SubItems[8].Text = "0";
        }

        private static void _SaveRecordToFile(ListViewItem Item, string FilePath)
        {
            _EditWorkingHours(Item);
            File.AppendAllText(FilePath, _ConvertRecordToLine(Item));
        }

        public static void SaveToFile(ListView listview, string FilePath)
        {
            foreach (ListViewItem Item in listview.Items)
            {
                _SaveRecordToFile(Item, FilePath);
            }
        }

        private static bool _IsDatesEqual(string Line, string Record)
        {
            DateTime DateTimeRecord;
            DateTime DateTimeLine;

            if (!DateTime.TryParse(Record, out DateTimeRecord))
                return true;

            if (!DateTime.TryParse(Line, out DateTimeLine))
                return true;

            return (DateTimeRecord == DateTimeLine);
        }

        private static void _AddLineToFile(string FilePath, string Line)
        {
            File.AppendAllText(FilePath, Line + Environment.NewLine);
        }

        private static void _AddLinesToFile(string FilePath, List<string> Lines)
        {
            File.WriteAllText(FilePath, "");

            foreach (string Line in Lines)
                _AddLineToFile(FilePath, Line);
        }

        public static string ConvertPathToDateString(string Path, bool IsDatePath)
        {
            return (IsDatePath) ? Path.Substring(3, Path.Length - 7) : Path;
        }

        public static string ConvertDateStringToPath(string Date)
        {
            return @"D:\" + Date + ".txt";
        }

        private static void _DeleteDuplicateRecords(string FilePath, string Record, bool IsDatePath)
        {
            List<string> Lines = new List<string>();

            foreach(string Line in File.ReadLines(FilePath))
            {
                if (!_IsDatesEqual(ConvertPathToDateString(Line, IsDatePath), ConvertPathToDateString(Record, IsDatePath)))
                    Lines.Add(Line);
            }

            _AddLinesToFile(FilePath, Lines);
        }

        public static void AddDateRecordToFile(string FilePath, string Record, bool IsDatePath = false)
        {
            _DeleteDuplicateRecords(FilePath, Record, IsDatePath);
            _AddLineToFile(FilePath, Record);
        }

        public static string GetDateFileName(string Date)
        {
            return @"D:\" + DateTime.Parse(Date).ToString("MM-dd-yyyy") + ".txt";
        }

        private static void _UpdateEmployee(Employee employee)
        {
            if (employee.IsEmpty())
                return;

            employee.UpdateWorkingHours(8);
            employee.Save();
        }

        public static void UpdateEmployees(ListView listview)
        {
            foreach (ListViewItem Item in listview.Items)
            {
                if(Item.Checked)
                {     
                    Employee Emp = Employee.Find(Convert.ToInt32(Item.SubItems[0].Text));
                    _UpdateEmployee(Emp);
                }
            }
        }
        
        private static void _DeleteEmployee(Employee employee)
        {
            if (employee.IsEmpty())
                return;

            employee.Delete();
        }

        public static void DeleteEmployee(int ID)
        {
            Employee Emp = Employee.Find(ID);
            _DeleteEmployee(Emp);
        }

        public static void UpdateChart(string ChartInfo, SystemChart SysChart, string SpecificDate = "")
        {
            if (ChartInfo == "")
                return;

            switch (ChartInfo)
            {
                case "Employees and Working Hours":
                    SysChart.ChangeChartInfo(SystemChart.enChartInfo.enEmployeesWithWorkingHours);
                    break;

                case "Dates and Working Hours":
                    SysChart.ChangeChartInfo(SystemChart.enChartInfo.enDatesWithWorkingHours);
                    break;

                case "Specific Date Details":
                    SysChart.ChangeChartInfo(SystemChart.enChartInfo.enSpecificDateDetails);
                    break;
            }

            SysChart.LoadChart(SpecificDate);
        }

        public static void ChangeChartType(string ChartType, SystemChart SysChart)
        {
            switch(ChartType)
            {
                case "Column":
                    SysChart.ChangeChartType(SeriesChartType.Column);
                    break;

                case "Line":
                    SysChart.ChangeChartType(SeriesChartType.Line);
                    break;

                case "Spline":
                    SysChart.ChangeChartType(SeriesChartType.Spline);
                    break;

                case "Spline Area":
                    SysChart.ChangeChartType(SeriesChartType.SplineArea);
                    break;
            }
        }

        public static void ChangeChartRecords(int Records, SystemChart SysChart)
        {
            SysChart.NumberOfChartRecords = Records;
        }

    }
}