using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using WindowsFormsApp3.Models;
using WindowsFormsApp3.Services;

namespace WindowsFormsApp3.Forms
{
    public partial class RatesForm : Form
    {
        private readonly RateRepository _repo;
        private bool _loading;

        public RatesForm(RateRepository repo)
        {
            InitializeComponent();
            _repo = repo;

            btnImport.Click += btnImport_Click;
            cmbDates.SelectedIndexChanged += cmbDates_SelectedIndexChanged;

            FillDates();
        }

        private void FillDates()
        {
            _loading = true;
            cmbDates.Items.Clear();
            foreach (DateTime d in _repo.Dates)
                cmbDates.Items.Add(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            _loading = false;

            if (cmbDates.Items.Count > 0)
                cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
            else
            {
                dgvRates.DataSource = null;
                lblInfo.Text = "لا توجد أسعار محملة";
            }
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading || cmbDates.SelectedItem == null) return;

            DateTime date = DateTime.ParseExact((string)cmbDates.SelectedItem,
                "yyyy-MM-dd", CultureInfo.InvariantCulture);
            DailyRates day = _repo.GetByDate(date);
            if (day == null) return;

            var rows = new List<RateRow>();
            foreach (var r in day.Rates)
                rows.Add(new RateRow
                {
                    Code = r.Key,
                    Name = CurrencyNames.Get(r.Key),
                    PerDollar = r.Value.ToString("F4", CultureInfo.InvariantCulture)
                });

            dgvRates.DataSource = rows;
            lblInfo.Text = "عدد العملات: " + rows.Count +
                "   |   تاريخ البيانات: " + cmbDates.SelectedItem;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "JSON files (*.json)|*.json";
                dlg.Multiselect = true;
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var errors = new List<string>();
                int ok = 0;
                foreach (string file in dlg.FileNames)
                {
                    try { _repo.LoadFile(file); ok++; }
                    catch (Exception ex) { errors.Add(ex.Message); }
                }

                FillDates();

                string msg = "تم استيراد " + ok + " ملف.";
                if (errors.Count > 0)
                    msg += "\n\nأخطاء:\n" + string.Join("\n", errors);
                MessageBox.Show(msg, "استيراد", MessageBoxButtons.OK,
                    errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            }
        }
    }
}