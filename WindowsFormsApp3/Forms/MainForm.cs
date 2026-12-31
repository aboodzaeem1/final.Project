using System;
using System.Windows.Forms;
using WindowsFormsApp3.Services;

namespace WindowsFormsApp3.Forms
{
    public partial class MainForm : Form
    {
        private readonly RateRepository _repo;
        private readonly ConversionService _converter;
        private readonly FavoritesService _favorites = new FavoritesService();
        private bool _menuExpanded = true;

        public MainForm(RateRepository repo, ConversionService converter)
        {
            InitializeComponent();
            _repo = repo;
            _converter = converter;

            btnToggle.Click += btnToggle_Click;
            btnHome.Click += (s, e) => ShowHome();
            btnLogout.Click += btnLogout_Click;
            btnRates.Click += (s, e) => ShowChild(new RatesForm(_repo));
            btnConvert.Click += (s, e) =>
            ShowChild(new ConvertForm(_repo, _converter, _favorites));
            btnFavorites.Click += (s, e) => ShowChild(new FavoritesForm(_favorites, (from
             , to) => ShowChild(new ConvertForm(_repo, _converter, _favorites, from, to))));
            btnHistory.Click += (s, e) => ShowChild(new HistoryForm(_repo));

            ShowHome();
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            _menuExpanded = !_menuExpanded;
            pnlMenu.Width = _menuExpanded ? 200 : 50;
        }

        public void ShowChild(Form child)
        {
            pnlContent.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            btnHistory.Click += (s, e) => ShowChild(new HistoryForm(_repo));
            child.Show();
        }

        private void ShowHome()
        {
            pnlContent.Controls.Clear();
            var lbl = new Label
            {
                Text = "مرحباً بك في نظام تحويل العملات\nاختر إحدى الوظائف من القائمة الجانبية",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Segoe UI", 16)
            };
            pnlContent.Controls.Add(lbl);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Retry;
            Close();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {

        }
    }
}