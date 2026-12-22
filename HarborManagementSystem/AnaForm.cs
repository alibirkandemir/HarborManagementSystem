using System;
using System.Drawing;
using System.Windows.Forms;

namespace HarborManagementSystem
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Yukle(object sender, EventArgs e)
        {
            OzetiGuncelle();
        }

        private void OzetiGuncelle()
        {
            var ozet = Services.LimanYoneticisi.Ornek.OzetiGetir();
            lblGemiler.Text = ozet.ToplamGemi.ToString();
            lblYanasmis.Text = ozet.YanasmisGemi.ToString();
            lblMusait.Text = ozet.MusaitRihtim.ToString();
            lblPersonel.Text = ozet.ToplamPersonel.ToString();
        }

        private void btnGemiler_Click(object sender, EventArgs e)
        {
            new Forms.GemiFormu().ShowDialog();
            OzetiGuncelle();
        }

        private void btnRihtimlar_Click(object sender, EventArgs e)
        {
            new Forms.RihtimFormu().ShowDialog();
            OzetiGuncelle();
        }

        private void btnKoordinasyon_Click(object sender, EventArgs e)
        {
            new Forms.KoordinasyonFormu().ShowDialog();
            OzetiGuncelle();
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            new Forms.PersonelFormu().ShowDialog();
            OzetiGuncelle();
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            new Forms.RaporFormu().ShowDialog();
        }
    }
}