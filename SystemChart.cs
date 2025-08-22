using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;

namespace Project_6
{
    class SystemChart
    {
        public enum enChartInfo
        {
            enEmployeesWithWorkingHours = 0,
            enDatesWithWorkingHours = 1,
            enSpecificDateDetails = 2
        }

        private Chart _Chart;
        private ChartData _ChartData;
        private enChartInfo _ChartInfo;
        private int _NumberOfChartRecords;

        public enChartInfo ChartInfo { set { this._ChartInfo = value; } get { return this._ChartInfo; } }
        public Chart ProjectChart { get { return this._Chart; } }
        public int NumberOfChartRecords { set { this._NumberOfChartRecords = value; } get { return this._NumberOfChartRecords; } }

        public SystemChart(Chart Projectchart)
        {
            this._Chart = Projectchart;
            this._ChartData = new ChartData(this);
            this._NumberOfChartRecords = 9;
            this.SetChartToDefault();
        }

        private void _SetAxisNames(string XAxisName, string YAxisName)
        {
            this._Chart.ChartAreas[0].AxisX.Title = XAxisName;
            this._Chart.ChartAreas[0].AxisY.Title = YAxisName;
        }

        public void SetChartToDefault()
        {
            this._Chart.Series[0].ChartType = SeriesChartType.Column;
            this._ChartInfo = enChartInfo.enEmployeesWithWorkingHours;
        }

        private void _ChangeAxisNames()
        {
            switch(this._ChartInfo)
            {
                case enChartInfo.enEmployeesWithWorkingHours:
                    {
                        _SetAxisNames("Employee Name", "Total Working Hours");
                        break;
                    }
                case enChartInfo.enDatesWithWorkingHours:
                    {
                        _SetAxisNames("Date", "Total Working Hours");
                        break;
                    }
                case enChartInfo.enSpecificDateDetails:
                    {
                        _SetAxisNames("Employee Name", "Working Hours");
                        break;
                    }
            }
        }

        public void ChangeChartType(SeriesChartType ChartType)
        {
            this._Chart.Series[0].ChartType = ChartType;
        }

        public void ChangeChartInfo(enChartInfo ChartInfo)
        {
            this._ChartInfo = ChartInfo;
        }

        public void LoadChart(string SpecificDate = "")
        {
            this._ChangeAxisNames();
            this._ChartData.LoadChart(SpecificDate);
        }
    }
}