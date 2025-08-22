using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_6
{
    class Employee
    {
        public enum enSaveResult { SaveSucceeded = 0, SaveFailedEmployeeExists = 1}
        public enum enMode { enCreateMode = 0, enUpdateMode = 1, enEmptyMode = 2 }

        private int _ID;
        private string _FirstName;
        private string _LastName;
        private string _Email;
        private string _Phone;
        private string _Gender;
        private string _Title;
        private float _Salary;
        private int _WorkingHours;
        private bool _MarkForDelete = false;
        private enMode _Mode;
        private DateTime _BirthDate;

        static private string _ConvertRecordToLine(Employee EmployeeRecord)
        {
            string Line = "";

            Line += EmployeeRecord._ID.ToString() + "|";
            Line += EmployeeRecord._FirstName + "|";
            Line += EmployeeRecord._LastName + "|";
            Line += EmployeeRecord._Email + "|";
            Line += EmployeeRecord._Phone + "|";
            Line += EmployeeRecord._Gender + "|";
            Line += EmployeeRecord._Title + "|";
            Line += EmployeeRecord._Salary.ToString() + "|";
            Line += EmployeeRecord._BirthDate.ToString() + "|";
            Line += EmployeeRecord._WorkingHours.ToString() + "\n";

            return Line;
        }

        static private Employee _ConvertLineToRecord(string Line)
        {
            string[] EmployeeRecord = Line.Split('|');

            return new Employee(Convert.ToInt32(EmployeeRecord[0]),EmployeeRecord[1], EmployeeRecord[2], EmployeeRecord[3], EmployeeRecord[4],
                EmployeeRecord[5], EmployeeRecord[6], Convert.ToSingle(EmployeeRecord[7]), DateTime.Parse(EmployeeRecord[8]), Convert.ToInt32(EmployeeRecord[9]), enMode.enUpdateMode);
        }

        private static List<Employee> _LoadEmployeesFromFile()
        {
            List<Employee> Employees = new List<Employee>();

            foreach (string RecordLine in File.ReadAllLines(Project.EmployeesFile))
            {
                Employees.Add(_ConvertLineToRecord(RecordLine));
            }

            return Employees;
        }

        private static Employee _GetEmptyEmployeeObject()
        {
            return new Employee(0, "", "", "", "", "", "", 0, DateTime.MinValue, 0, enMode.enEmptyMode);
        }

        public Employee(int ID, string FirstName, string LastName, string Email, string Phone, string Gender,
            string Title, float Salary, DateTime BirthDate, int WorkingHours, enMode Mode)
        {
            this._ID = ID;
            this._FirstName = FirstName;
            this._LastName = LastName;
            this._Email = Email;
            this._Phone = Phone;
            this._Gender = Gender;
            this._Title = Title;
            this._Salary = Salary;
            this._BirthDate = BirthDate;
            this._WorkingHours = WorkingHours;
            this._Mode = Mode;
        }

        public int ID { get { return this._ID; } }
        public string FirstName { set {_FirstName = value; } get { return _FirstName; } }
        public string LastName { set { _LastName = value; } get { return _LastName; } }

        public string FullName { get { return $"{this._FirstName}  {this._LastName}"; } }
        public string Email { set { _Email = value; } get { return _Email; } }
        public string Phone { set { _Phone = value; } get { return _Phone; } }
        public string Gender { set { _Gender = value; } get { return _Gender; } }
        public string Title { set { _Title = value; } get { return _Title; } }
        public float Salary { set { _Salary = value; } get { return _Salary; } }
        public DateTime BirthDate { set { _BirthDate = value; } get { return _BirthDate; } }
        public int WorkingHours { set { _WorkingHours = value; } get { return _WorkingHours; } }

        public bool IsEmployeeExist(int ID, string Email)
        {
            List<Employee> Employees = _LoadEmployeesFromFile();

            foreach (Employee employee in Employees)
            {
                if (employee._ID == ID || employee._Email == Email)
                    return true;
            }

            return false;
        }

        public bool IsEmpty()
        {
            return (this._Mode == enMode.enEmptyMode);
        }

        private void _Create()
        {
            File.AppendAllText(Project.EmployeesFile, _ConvertRecordToLine(this));
        }

        private void _AddLineToFile(string Line)
        {
            File.AppendAllText(Project.EmployeesFile, Line);
        }

        private void _SaveEmployeesToFile(List<Employee> Employees)
        {
            File.WriteAllText(Project.EmployeesFile, "");

            foreach (Employee employee in Employees)
            {
                if (employee._MarkForDelete == false)
                    _AddLineToFile(_ConvertRecordToLine(employee));
            }
        }

        public void Delete()
        {
            List<Employee> Employees = _LoadEmployeesFromFile();

            for(int i = 0; i < Employees.Count; i++)
            {
                if (Employees[i]._ID == this._ID)
                {
                    Employees[i]._MarkForDelete = true;
                    break;
                }
            }

            _SaveEmployeesToFile(Employees);
        }

        private void _Update()
        {
            List<Employee> Employees = _LoadEmployeesFromFile();

            for (int i = 0; i < Employees.Count; i++)
            {
                if(Employees[i]._ID == this._ID)
                {
                    Employees[i] = this;
                    break;
                }
            }

            _SaveEmployeesToFile(Employees);
        }

        public enSaveResult Save()
        {
            switch (this._Mode)
            {
                case enMode.enCreateMode:
                    {
                        if (IsEmployeeExist(this._ID, this._Email))
                            return enSaveResult.SaveFailedEmployeeExists;

                        _Create();

                        this._Mode = enMode.enUpdateMode;
                        return enSaveResult.SaveSucceeded;
                    }
                case enMode.enUpdateMode:
                    {
                        _Update();
                        return enSaveResult.SaveSucceeded;
                    }
            }

            return enSaveResult.SaveSucceeded;
        }

        public static List<Employee> GetAllEmployees()
        {
            return _LoadEmployeesFromFile();
        }

        public void UpdateWorkingHours(int Hours)
        {
            this._WorkingHours += Hours;
        }

        public static Employee Find(int ID)
        {
            List<Employee> Employees = _LoadEmployeesFromFile();

            foreach(Employee employee in Employees)
            {
                if (employee._ID == ID)
                    return employee;
            }

            return _GetEmptyEmployeeObject();
        }
    }
}