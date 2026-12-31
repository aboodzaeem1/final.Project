using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsFormsApp3.Models;
using WindowsFormsApp3.Services;

namespace WindowsFormsApp3.Forms
{
    public partial class FavoritesForm : Form
    {
        private readonly FavoritesService _favorites;
        private readonly Action<string, string> _usePair;

        public FavoritesForm(FavoritesService favorites, Action<string, string> usePair)
        {
            InitializeComponent();
            _favorites = favorites;
            _usePair = usePair;

            btnUse.Click += (s, e) => UseSelected();
            btnDelete.Click += btnDelete_Click;
            dgvFav.CellDoubleClick += dgvFav_CellDoubleClick;
            dgvFav.AutoGenerateColumns = false;

            Reload();
        }

        private void Reload()
        {
            var rows = new List<FavoriteRow>();
            foreach (var p in _favorites.Pairs)
                rows.Add(new FavoriteRow { From = p.Item1, To = p.Item2 });
            dgvFav.DataSource = null;
            dgvFav.DataSource = rows;
        }

        private void UseSelected()
        {
            if (dgvFav.CurrentRow == null)
            {
                Msg("اختر زوجاً أولاً");
                return;
            }
            var row = (FavoriteRow)dgvFav.CurrentRow.DataBoundItem;
            _usePair(row.From, row.To);
        }

        private void dgvFav_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // تجاهل رؤوس الأعمدة
            UseSelected();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFav.CurrentRow == null)
            {
                Msg("اختر زوجاً أولاً");
                return;
            }
            _favorites.RemoveAt(dgvFav.CurrentRow.Index);
            Reload();
        }

        private void Msg(string text)
        {
            MessageBox.Show(text, "المفضلة", MessageBoxButtons.OK,
                MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}