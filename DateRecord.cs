using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_6
{
    class DateRecord
    {
        private int _ID;
        private string _FirstName;
        private string _LastName;
        private string _Email;
        private string _Phone;
        private string _Title;
        private string _Gender;
        private float _Salary;
        private int _WorkingHours;

        public int ID { get { return this._ID; } }
        public string FirstName { set { this._FirstName = value; } get { return this._FirstName; } }
        public string LastName { set { this._LastName = value; } get { return this._LastName; } }
        public string FullName { get { return $"{this._FirstName} {this._LastName}"; } }
        public string Email { set { this._Email = value; } get { return this._Email; } }
        public string Phone { set { this._Phone = value; } get { return this._Phone; } }
        public string Title { set { this._Title = value; } get { return this._Title; } }
        public string Gender { set { this._Gender = value; } get { return this._Gender; } }
        public float Salary { set { this._Salary = value; } get { return this._Salary; } }
        public int WorkingHours { set { this._WorkingHours = value; } get { return this._WorkingHours; } }

        public DateRecord(int ID, string FirstName, string LastName, string Email, string Phone, string Gender ,string Title, float Salary, int WorkingHours)
        {
            this._ID = ID;
            this._FirstName = FirstName;
            this._LastName = LastName;
            this._Email = Email;
            this._Phone = Phone;
            this._Title = Title;
            this._Gender = Gender;
            this._Salary = Salary;
            this._WorkingHours = WorkingHours;
        }

        public static DateRecord ConvertLineToRecord(string Line)
        {
            string[] LineRecord = Line.Split('|');

            return new DateRecord(Convert.ToInt32(LineRecord[0]), LineRecord[1], LineRecord[2], LineRecord[3], LineRecord[4],
                LineRecord[5], LineRecord[6] ,Convert.ToSingle(LineRecord[7]), Convert.ToInt32(LineRecord[8]));
        }
    }
}