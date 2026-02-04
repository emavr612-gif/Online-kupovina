using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vjezba3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void rbDesktop_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbLaptop_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbMobilni_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbGps_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbProizvodac_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbProcesor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbMemorija_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pbSlika_Click(object sender, EventArgs e)
        {

        }

        private void cbPlacanje_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbKuna_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbEuro_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lbKartice_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtImePrezime_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAdresa_TextChanged(object sender, EventArgs e)
        {

        }

        private void gbOsobniPodaci_Enter(object sender, EventArgs e)
        {

        }

        private void mtbZiroRacun_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void mKalendar_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {

        }

        private void btnPotvrdi_Click(object sender, EventArgs e)
        {
            // osobni
            string ime = txtImePrezime.Text;
            string adresa = txtAdresa.Text;

            string valuta = "Kuna";
            if (cbEuro.Checked) valuta = "Euro";

            string placanje = "Gotovina";
            if (cbPlacanje.Checked) placanje = "Kartica";

            string kartica = "";
            if (lbKartice.SelectedItem != null)
                kartica = lbKartice.SelectedItem.ToString();

            // proizvodi
            string tip = "";
            if (rbDesktop.Checked) tip = "Desktop";
            else if (rbLaptop.Checked) tip = "Laptop";
            else if (rbMobilni.Checked) tip = "Mobilni";
            else if (rbGps.Checked) tip = "GPS";

            string proizvodac = cbProizvodac.Text;
            string procesor = cbProcesor.Text;
            string memorija = cbMemorija.Text;

            // datum nardz
            string datum = mKalendar.SelectionStart.ToShortDateString();

            // razunaj cijene
            double cijena = 0;
            if (tip == "Desktop") cijena = 500;
            else if (tip == "Laptop") cijena = 700;
            else if (tip == "Mobilni") cijena = 300;
            else if (tip == "GPS") cijena = 200;

            //najbolja cijena + popust
            double popust = 0;
            if (tip == "Laptop") popust = cijena * 0.1;

            double ukupno = cijena - popust;

            // ispis
            string poruka = "=== Narudžba ===\n\n" +
                "Ime i prezime: " + ime + "\n" +
                "Adresa: " + adresa + "\n" +
                "Datum narudžbe: " + datum + "\n\n" +
                "Proizvod: " + tip + "\n" +
                "Proizvođač: " + proizvodac + "\n" +
                "Procesor: " + procesor + "\n" +
                "Memorija: " + memorija + "\n\n" +
                "Način plaćanja: " + placanje + "\n" +
                "Kartica: " + kartica + "\n\n" +
                "Cijena: " + cijena + " " + valuta + "\n" +
                "Popust: " + popust + " " + valuta + "\n" +
                "Ukupno za plaćanje: " + ukupno + " " + valuta;

            MessageBox.Show(poruka, "Potvrda narudžbe");
        }

    }
}

