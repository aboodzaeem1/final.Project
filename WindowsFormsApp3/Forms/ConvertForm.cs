using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp3.Services;

namespace WindowsFormsApp3.Forms
{
    public partial class ConvertForm : Form
    {
        private readonly RateRepository _repo;
        private readonly ConversionService _converter;
        private readonly FavoritesService _favorites;

        public ConvertForm(RateRepository repo, ConversionService converter,
                           FavoritesService favorites,
                           string from = null, string to = null)
        {
            InitializeComponent();
            _repo = repo;
            _converter = converter;
            _favorites = favorites;

            var codes = _converter.GetAvailableCurrencies();
            cmbFrom.DataSource = codes.ToArray();
            cmbTo.DataSource = codes.ToArray();

            if (from != null && codes.Contains(from)) cmbFrom.SelectedItem = from;
            else if (codes.Contains("USD")) cmbFrom.SelectedItem = "USD";
            if (to != null && codes.Contains(to)) cmbTo.SelectedItem = to;
            else if (codes.Contains("ILS")) cmbTo.SelectedItem = "ILS";

            lblLatest.Text = _repo.Latest == null ? "لا توجد أسعار"
                : "أحدث تاريخ للأسعار: " + _repo.Latest.Date.ToString("yyyy-MM-dd");

            txtAmount.Text = "100";
            btnConvert.Click += (s, e) => DoConvert(true);
            btnSwap.Click += btnSwap_Click;
            btnFav.Click += btnFav_Click;
            txtAmount.TextChanged += (s, e) => DoConvert(false);
            cmbFrom.SelectedIndexChanged += (s, e) => DoConvert(false);
            cmbTo.SelectedIndexChanged += (s, e) => DoConvert(false);

            DoConvert(false);
        }

        // showErrors=true عند ضغط الزر، وfalse عند التحديث التلقائي
        private void DoConvert(bool showErrors)
        {
            txtResult.Text = "";
            lblRate.Text = "";
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, NumberStyles.Number,
                CultureInfo.InvariantCulture, out amount) || amount < 0)
            {
                if (showErrors)
                    MessageBox.Show("أدخل مبلغاً رقمياً غير سالب", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            string from = (string)cmbFrom.SelectedItem;
            string to = (string)cmbTo.SelectedItem;
            try
            {
                decimal result = _converter.Convert(amount, from, to);
                txtResult.Text = result.ToString("F4", CultureInfo.InvariantCulture) + " " + to;
                lblRate.Text = "1 " + from + " = " +
                    _converter.GetUnitRate(from, to).ToString("F6", CultureInfo.InvariantCulture)
                    + " " + to;
            }
            catch (Exception ex)
            {
                if (showErrors) MessageBox.Show(ex.Message, "خطأ");
            }
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object tmp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = tmp;
            DoConvert(false);
        }

        private void btnFav_Click(object sender, EventArgs e)
        {
            string from = (string)cmbFrom.SelectedItem;
            string to = (string)cmbTo.SelectedItem;
            bool added = _favorites.Add(from, to);
            MessageBox.Show(added ? "تمت الإضافة للمفضلة" : "الزوج موجود مسبقاً",
                "المفضلة", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}