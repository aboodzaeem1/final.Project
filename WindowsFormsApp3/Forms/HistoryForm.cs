using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using WindowsFormsApp3.Models;
using WindowsFormsApp3.Services;

namespace WindowsFormsApp3.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly RateRepository _repo;

        public HistoryForm(RateRepository repo)
        {
            InitializeComponent();
            _repo = repo;

            if (_repo.Dates.Count > 0)
            {
                dtFrom.Value = _repo.Dates[0];
                dtTo.Value = _repo.Dates[_repo.Dates.Count - 1];
                cmbCurrency.DataSource = _repo.Latest.Rates.Keys
                    .Where(c => c != "USD").ToArray();
            }
            btnShow.Click += btnShow_Click;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            lblStats.Text = "";

            if (cmbCurrency.SelectedItem == null) { Msg("لا توجد عملات متاحة"); return; }
            if (dtFrom.Value.Date > dtTo.Value.Date)
            {
                Msg("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                return;
            }

            string code = (string)cmbCurrency.SelectedItem;
            var points = new List<RatePoint>();
            foreach (DailyRates day in _repo.GetRange(dtFrom.Value, dtTo.Value))
                if (day.Rates.ContainsKey(code))
                    points.Add(new RatePoint { Date = day.Date, Rate = day.Rates[code] });
            points = points.OrderBy(p => p.Date).ToList();

            if (points.Count == 0) { Msg("لا توجد بيانات في هذه الفترة"); return; }

            var series = new Series("USD → " + code)
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8
            };
            foreach (var p in points)
                series.Points.AddXY(p.Date.ToString("dd-MM", CultureInfo.InvariantCulture), (double)p.Rate);
            chart1.Series.Add(series);

            lblStats.Text = "عدد الأيام: " + points.Count +
                "   |   أدنى: " + points.Min(p => p.Rate).ToString("F4", CultureInfo.InvariantCulture) +
                "   |   أعلى: " + points.Max(p => p.Rate).ToString("F4", CultureInfo.InvariantCulture) +
                "   |   المتوسط: " + points.Average(p => p.Rate).ToString("F4", CultureInfo.InvariantCulture);
        }

        private void Msg(string text)
        {
            MessageBox.Show(text, "التحليل التاريخي", MessageBoxButtons.OK,
                MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}