using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Project_6
{
    static class ProjectData
    {
        private static List<List<string>> _GetDataList()
        {
            List<List<string>> Data = new List<List<string>>();

            Data.Add(new List<string>());
            Data.Add(new List<string>());

            return Data;
        }

        public static List<List<string>> GetEmployeesWithWorkingHours()
        {
            List<List<string>> Data = _GetDataList();

            List<Employee> Employees = Employee.GetAllEmployees();

            for (int i = 0; i < Employees.Count; i++)
            {
                Data[0].Add(Employees[i].FullName);
                Data[1].Add(Employees[i].WorkingHours.ToString());
            }

            return Data;
        }

        private static string _GetWorkingHoursFromLine(string Line)
        {
            string WorkingHours = "";

            for(int i = Line.Length - 1; i >= 0; i--)
            {
                if (Line[i] == '|')
                    break;

                WorkingHours += Line[i];
            }

            return WorkingHours;
        }

        private static string _GetDateTotalWorkingHours(string DateFilePath)
        {
            double TotalWorkingHours = 0;

            foreach(string Line in File.ReadLines(DateFilePath))
            {
                TotalWorkingHours += Convert.ToDouble(_GetWorkingHoursFromLine(Line));
            }

            return TotalWorkingHours.ToString();
        }

        public static List<List<string>> GetDatesWithWorkingHours()
        {
            List<List<string>> Data = _GetDataList();

            foreach (string DatePath in File.ReadAllLines(Project.DatesFilePaths))
            {
                Data[0].Add(Project.ConvertPathToDateString(DatePath, true));
                Data[1].Add(_GetDateTotalWorkingHours(DatePath));
            }

            return Data;
        }

        public static List<List<string>> GetSpecificDateDetails(string Date)
        {
            List<List<string>> Data = _GetDataList();

            string DatePath = Project.ConvertDateStringToPath(Date);

            foreach(string Line in File.ReadLines(DatePath))
            {
                DateRecord Record = DateRecord.ConvertLineToRecord(Line);

                Data[0].Add(Record.FullName);
                Data[1].Add(Record.WorkingHours.ToString());
            }

            return Data;
        }
    }
}