using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace Project_6
{
    class ChartData
    {
        private SystemChart _Chart;
        private List<List<string>> _Cols;

        public ChartData(SystemChart chart)
        {
            this._Chart = chart;
            this._Cols = new List<List<string>>();
        }

        private void _ValidateChartRecordsNumber()
        {
            int DataSize = _Cols[0].Count;

            if (_Chart.NumberOfChartRecords > DataSize)
                _Chart.NumberOfChartRecords = DataSize;
        }

        private void _AddPointToAxis(string XValue, double YValue)
        {
            this._Chart.ProjectChart.Series[0].Points.AddXY(XValue, YValue);
        }

        private void _AddPointsToChart()
        {
            _ValidateChartRecordsNumber();

            for (int i = 0; i < _Chart.NumberOfChartRecords; i++)
            {
                _AddPointToAxis(_Cols[0][i], Convert.ToDouble(_Cols[1][i]));
            }
        }

        private void _LoadChartData(List<List<string>> Data)
        {
            this._Cols = Data;
        }

        private void _Clear()
        {
            this._Cols.Clear();
            this._Chart.ProjectChart.Series[0].Points.Clear();
            //this._Chart.NumberOfChartRecords = 9;
        }

        public void LoadChart(string SpecificDate = "")
        {
            _Clear();
            _Load(SpecificDate);
            _AddPointsToChart();
        }

        public void _Load(string SpecificDate = "")
        {
            switch (this._Chart.ChartInfo)
            {
                case SystemChart.enChartInfo.enEmployeesWithWorkingHours:
                    {
                        _LoadChartData(ProjectData.GetEmployeesWithWorkingHours());
                        break;
                    }
                case SystemChart.enChartInfo.enDatesWithWorkingHours:
                    {
                        _LoadChartData(ProjectData.GetDatesWithWorkingHours());
                        break;
                    }
                case SystemChart.enChartInfo.enSpecificDateDetails:
                    {
                        _LoadChartData(ProjectData.GetSpecificDateDetails(SpecificDate));
                        break;
                    }
            }
        }
    }
}