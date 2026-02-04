namespace vjezba3
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.gbProizvodi = new System.Windows.Forms.GroupBox();
            this.rbGps = new System.Windows.Forms.RadioButton();
            this.rbMobilni = new System.Windows.Forms.RadioButton();
            this.rbLaptop = new System.Windows.Forms.RadioButton();
            this.rbDesktop = new System.Windows.Forms.RadioButton();
            this.lblProizvodac = new System.Windows.Forms.Label();
            this.lblProcesor = new System.Windows.Forms.Label();
            this.lblMemorija = new System.Windows.Forms.Label();
            this.cbProizvodac = new System.Windows.Forms.ComboBox();
            this.cbProcesor = new System.Windows.Forms.ComboBox();
            this.cbMemorija = new System.Windows.Forms.ComboBox();
            this.pbSlika = new System.Windows.Forms.PictureBox();
            this.cbPlacanje = new System.Windows.Forms.CheckBox();
            this.gbPlacanje = new System.Windows.Forms.GroupBox();
            this.gbOsobniPodaci = new System.Windows.Forms.GroupBox();
            this.mtbZiroRacun = new System.Windows.Forms.MaskedTextBox();
            this.txtAdresa = new System.Windows.Forms.TextBox();
            this.txtImePrezime = new System.Windows.Forms.TextBox();
            this.lblGiro = new System.Windows.Forms.Label();
            this.lblAdresa = new System.Windows.Forms.Label();
            this.lblImePrezime = new System.Windows.Forms.Label();
            this.lbKartice = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbEuro = new System.Windows.Forms.CheckBox();
            this.cbKuna = new System.Windows.Forms.CheckBox();
            this.mKalendar = new System.Windows.Forms.MonthCalendar();
            this.btnIzlaz = new System.Windows.Forms.Button();
            this.btnPotvrdi = new System.Windows.Forms.Button();
            this.gbProizvodi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSlika)).BeginInit();
            this.gbPlacanje.SuspendLayout();
            this.gbOsobniPodaci.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 14F);
            this.label1.Location = new System.Drawing.Point(201, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(448, 75);
            this.label1.TabIndex = 0;
            this.label1.Text = "Online kupovina-najbolja ponuda";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gbProizvodi
            // 
            this.gbProizvodi.Controls.Add(this.rbGps);
            this.gbProizvodi.Controls.Add(this.rbMobilni);
            this.gbProizvodi.Controls.Add(this.rbLaptop);
            this.gbProizvodi.Controls.Add(this.rbDesktop);
            this.gbProizvodi.Location = new System.Drawing.Point(18, 91);
            this.gbProizvodi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbProizvodi.Name = "gbProizvodi";
            this.gbProizvodi.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbProizvodi.Size = new System.Drawing.Size(188, 194);
            this.gbProizvodi.TabIndex = 1;
            this.gbProizvodi.TabStop = false;
            this.gbProizvodi.Text = "Proizvodi";
            // 
            // rbGps
            // 
            this.rbGps.AutoSize = true;
            this.rbGps.Location = new System.Drawing.Point(9, 135);
            this.rbGps.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbGps.Name = "rbGps";
            this.rbGps.Size = new System.Drawing.Size(116, 24);
            this.rbGps.TabIndex = 5;
            this.rbGps.TabStop = true;
            this.rbGps.Text = "GPS uredaj";
            this.rbGps.UseVisualStyleBackColor = true;
            this.rbGps.CheckedChanged += new System.EventHandler(this.rbGps_CheckedChanged);
            // 
            // rbMobilni
            // 
            this.rbMobilni.AutoSize = true;
            this.rbMobilni.Location = new System.Drawing.Point(9, 100);
            this.rbMobilni.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbMobilni.Name = "rbMobilni";
            this.rbMobilni.Size = new System.Drawing.Size(136, 24);
            this.rbMobilni.TabIndex = 4;
            this.rbMobilni.TabStop = true;
            this.rbMobilni.Text = "Mobilni telefon";
            this.rbMobilni.UseVisualStyleBackColor = true;
            this.rbMobilni.CheckedChanged += new System.EventHandler(this.rbMobilni_CheckedChanged);
            // 
            // rbLaptop
            // 
            this.rbLaptop.AutoSize = true;
            this.rbLaptop.Location = new System.Drawing.Point(9, 65);
            this.rbLaptop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbLaptop.Name = "rbLaptop";
            this.rbLaptop.Size = new System.Drawing.Size(149, 24);
            this.rbLaptop.TabIndex = 3;
            this.rbLaptop.TabStop = true;
            this.rbLaptop.Text = "Laptop racunalo";
            this.rbLaptop.UseVisualStyleBackColor = true;
            this.rbLaptop.CheckedChanged += new System.EventHandler(this.rbLaptop_CheckedChanged);
            // 
            // rbDesktop
            // 
            this.rbDesktop.AutoSize = true;
            this.rbDesktop.Location = new System.Drawing.Point(9, 29);
            this.rbDesktop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbDesktop.Name = "rbDesktop";
            this.rbDesktop.Size = new System.Drawing.Size(159, 24);
            this.rbDesktop.TabIndex = 2;
            this.rbDesktop.TabStop = true;
            this.rbDesktop.Text = "Desktop racunalo";
            this.rbDesktop.UseVisualStyleBackColor = true;
            this.rbDesktop.CheckedChanged += new System.EventHandler(this.rbDesktop_CheckedChanged);
            // 
            // lblProizvodac
            // 
            this.lblProizvodac.AutoSize = true;
            this.lblProizvodac.Location = new System.Drawing.Point(237, 89);
            this.lblProizvodac.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProizvodac.Name = "lblProizvodac";
            this.lblProizvodac.Size = new System.Drawing.Size(90, 20);
            this.lblProizvodac.TabIndex = 2;
            this.lblProizvodac.Text = "Proizvodac:";
            this.lblProizvodac.Visible = false;
            // 
            // lblProcesor
            // 
            this.lblProcesor.AutoSize = true;
            this.lblProcesor.Location = new System.Drawing.Point(237, 155);
            this.lblProcesor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProcesor.Name = "lblProcesor";
            this.lblProcesor.Size = new System.Drawing.Size(76, 20);
            this.lblProcesor.TabIndex = 3;
            this.lblProcesor.Text = "Procesor:";
            // 
            // lblMemorija
            // 
            this.lblMemorija.AutoSize = true;
            this.lblMemorija.Location = new System.Drawing.Point(237, 226);
            this.lblMemorija.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMemorija.Name = "lblMemorija";
            this.lblMemorija.Size = new System.Drawing.Size(77, 20);
            this.lblMemorija.TabIndex = 4;
            this.lblMemorija.Text = "Memorija:";
            // 
            // cbProizvodac
            // 
            this.cbProizvodac.FormattingEnabled = true;
            this.cbProizvodac.Location = new System.Drawing.Point(242, 114);
            this.cbProizvodac.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbProizvodac.Name = "cbProizvodac";
            this.cbProizvodac.Size = new System.Drawing.Size(254, 28);
            this.cbProizvodac.TabIndex = 5;
            this.cbProizvodac.Visible = false;
            this.cbProizvodac.SelectedIndexChanged += new System.EventHandler(this.cbProizvodac_SelectedIndexChanged);
            // 
            // cbProcesor
            // 
            this.cbProcesor.FormattingEnabled = true;
            this.cbProcesor.Location = new System.Drawing.Point(242, 180);
            this.cbProcesor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbProcesor.Name = "cbProcesor";
            this.cbProcesor.Size = new System.Drawing.Size(254, 28);
            this.cbProcesor.TabIndex = 6;
            this.cbProcesor.Visible = false;
            this.cbProcesor.SelectedIndexChanged += new System.EventHandler(this.cbProcesor_SelectedIndexChanged);
            // 
            // cbMemorija
            // 
            this.cbMemorija.FormattingEnabled = true;
            this.cbMemorija.Location = new System.Drawing.Point(242, 252);
            this.cbMemorija.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbMemorija.Name = "cbMemorija";
            this.cbMemorija.Size = new System.Drawing.Size(254, 28);
            this.cbMemorija.TabIndex = 7;
            this.cbMemorija.Visible = false;
            this.cbMemorija.SelectedIndexChanged += new System.EventHandler(this.cbMemorija_SelectedIndexChanged);
            // 
            // pbSlika
            // 
            this.pbSlika.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbSlika.Location = new System.Drawing.Point(542, 89);
            this.pbSlika.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbSlika.Name = "pbSlika";
            this.pbSlika.Size = new System.Drawing.Size(277, 310);
            this.pbSlika.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbSlika.TabIndex = 8;
            this.pbSlika.TabStop = false;
            this.pbSlika.Click += new System.EventHandler(this.pbSlika_Click);
            // 
            // cbPlacanje
            // 
            this.cbPlacanje.AutoSize = true;
            this.cbPlacanje.Location = new System.Drawing.Point(18, 309);
            this.cbPlacanje.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbPlacanje.Name = "cbPlacanje";
            this.cbPlacanje.Size = new System.Drawing.Size(95, 24);
            this.cbPlacanje.TabIndex = 9;
            this.cbPlacanje.Text = "Placanje";
            this.cbPlacanje.UseVisualStyleBackColor = true;
            this.cbPlacanje.CheckedChanged += new System.EventHandler(this.cbPlacanje_CheckedChanged);
            // 
            // gbPlacanje
            // 
            this.gbPlacanje.Controls.Add(this.gbOsobniPodaci);
            this.gbPlacanje.Controls.Add(this.lbKartice);
            this.gbPlacanje.Controls.Add(this.label2);
            this.gbPlacanje.Controls.Add(this.cbEuro);
            this.gbPlacanje.Controls.Add(this.cbKuna);
            this.gbPlacanje.Location = new System.Drawing.Point(18, 345);
            this.gbPlacanje.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbPlacanje.Name = "gbPlacanje";
            this.gbPlacanje.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbPlacanje.Size = new System.Drawing.Size(483, 288);
            this.gbPlacanje.TabIndex = 10;
            this.gbPlacanje.TabStop = false;
            this.gbPlacanje.Text = "Placanje";
            // 
            // gbOsobniPodaci
            // 
            this.gbOsobniPodaci.Controls.Add(this.mtbZiroRacun);
            this.gbOsobniPodaci.Controls.Add(this.txtAdresa);
            this.gbOsobniPodaci.Controls.Add(this.txtImePrezime);
            this.gbOsobniPodaci.Controls.Add(this.lblGiro);
            this.gbOsobniPodaci.Controls.Add(this.lblAdresa);
            this.gbOsobniPodaci.Controls.Add(this.lblImePrezime);
            this.gbOsobniPodaci.Location = new System.Drawing.Point(180, 29);
            this.gbOsobniPodaci.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbOsobniPodaci.Name = "gbOsobniPodaci";
            this.gbOsobniPodaci.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbOsobniPodaci.Size = new System.Drawing.Size(288, 240);
            this.gbOsobniPodaci.TabIndex = 4;
            this.gbOsobniPodaci.TabStop = false;
            this.gbOsobniPodaci.Text = "Osobni podaci";
            this.gbOsobniPodaci.Enter += new System.EventHandler(this.gbOsobniPodaci_Enter);
            // 
            // mtbZiroRacun
            // 
            this.mtbZiroRacun.Location = new System.Drawing.Point(9, 200);
            this.mtbZiroRacun.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.mtbZiroRacun.Mask = "000-0000000000000-00";
            this.mtbZiroRacun.Name = "mtbZiroRacun";
            this.mtbZiroRacun.Size = new System.Drawing.Size(266, 26);
            this.mtbZiroRacun.TabIndex = 5;
            this.mtbZiroRacun.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.mtbZiroRacun_MaskInputRejected);
            // 
            // txtAdresa
            // 
            this.txtAdresa.Location = new System.Drawing.Point(9, 123);
            this.txtAdresa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAdresa.Name = "txtAdresa";
            this.txtAdresa.Size = new System.Drawing.Size(266, 26);
            this.txtAdresa.TabIndex = 4;
            this.txtAdresa.TextChanged += new System.EventHandler(this.txtAdresa_TextChanged);
            // 
            // txtImePrezime
            // 
            this.txtImePrezime.Location = new System.Drawing.Point(9, 49);
            this.txtImePrezime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtImePrezime.Name = "txtImePrezime";
            this.txtImePrezime.Size = new System.Drawing.Size(266, 26);
            this.txtImePrezime.TabIndex = 3;
            this.txtImePrezime.TextChanged += new System.EventHandler(this.txtImePrezime_TextChanged);
            // 
            // lblGiro
            // 
            this.lblGiro.AutoSize = true;
            this.lblGiro.Location = new System.Drawing.Point(9, 174);
            this.lblGiro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGiro.Name = "lblGiro";
            this.lblGiro.Size = new System.Drawing.Size(85, 20);
            this.lblGiro.TabIndex = 2;
            this.lblGiro.Text = "Ziro-racun:";
            // 
            // lblAdresa
            // 
            this.lblAdresa.AutoSize = true;
            this.lblAdresa.Location = new System.Drawing.Point(9, 98);
            this.lblAdresa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdresa.Name = "lblAdresa";
            this.lblAdresa.Size = new System.Drawing.Size(64, 20);
            this.lblAdresa.TabIndex = 1;
            this.lblAdresa.Text = "Adresa:";
            // 
            // lblImePrezime
            // 
            this.lblImePrezime.AutoSize = true;
            this.lblImePrezime.Location = new System.Drawing.Point(9, 25);
            this.lblImePrezime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblImePrezime.Name = "lblImePrezime";
            this.lblImePrezime.Size = new System.Drawing.Size(107, 20);
            this.lblImePrezime.TabIndex = 0;
            this.lblImePrezime.Text = "Ime i prezime:";
            // 
            // lbKartice
            // 
            this.lbKartice.FormattingEnabled = true;
            this.lbKartice.ItemHeight = 20;
            this.lbKartice.Location = new System.Drawing.Point(14, 109);
            this.lbKartice.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lbKartice.Name = "lbKartice";
            this.lbKartice.Size = new System.Drawing.Size(156, 164);
            this.lbKartice.TabIndex = 3;
            this.lbKartice.SelectedIndexChanged += new System.EventHandler(this.lbKartice_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 85);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Placanje karticom";
            // 
            // cbEuro
            // 
            this.cbEuro.AutoSize = true;
            this.cbEuro.Location = new System.Drawing.Point(90, 29);
            this.cbEuro.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbEuro.Name = "cbEuro";
            this.cbEuro.Size = new System.Drawing.Size(69, 24);
            this.cbEuro.TabIndex = 1;
            this.cbEuro.Text = "Euro";
            this.cbEuro.UseVisualStyleBackColor = true;
            this.cbEuro.CheckedChanged += new System.EventHandler(this.cbEuro_CheckedChanged);
            // 
            // cbKuna
            // 
            this.cbKuna.AutoSize = true;
            this.cbKuna.Location = new System.Drawing.Point(9, 29);
            this.cbKuna.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbKuna.Name = "cbKuna";
            this.cbKuna.Size = new System.Drawing.Size(72, 24);
            this.cbKuna.TabIndex = 0;
            this.cbKuna.Text = "Kuna";
            this.cbKuna.UseVisualStyleBackColor = true;
            this.cbKuna.CheckedChanged += new System.EventHandler(this.cbKuna_CheckedChanged);
            // 
            // mKalendar
            // 
            this.mKalendar.Location = new System.Drawing.Point(542, 426);
            this.mKalendar.Margin = new System.Windows.Forms.Padding(14);
            this.mKalendar.Name = "mKalendar";
            this.mKalendar.TabIndex = 11;
            this.mKalendar.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.mKalendar_DateChanged);
            // 
            // btnIzlaz
            // 
            this.btnIzlaz.Location = new System.Drawing.Point(18, 652);
            this.btnIzlaz.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnIzlaz.Name = "btnIzlaz";
            this.btnIzlaz.Size = new System.Drawing.Size(135, 31);
            this.btnIzlaz.TabIndex = 12;
            this.btnIzlaz.Text = "Izlaz";
            this.btnIzlaz.UseVisualStyleBackColor = true;
            this.btnIzlaz.Click += new System.EventHandler(this.btnIzlaz_Click);
            // 
            // btnPotvrdi
            // 
            this.btnPotvrdi.Location = new System.Drawing.Point(198, 652);
            this.btnPotvrdi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPotvrdi.Name = "btnPotvrdi";
            this.btnPotvrdi.Size = new System.Drawing.Size(135, 31);
            this.btnPotvrdi.TabIndex = 13;
            this.btnPotvrdi.Text = "Potvrdi";
            this.btnPotvrdi.UseVisualStyleBackColor = true;
            this.btnPotvrdi.Click += new System.EventHandler(this.btnPotvrdi_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(849, 702);
            this.Controls.Add(this.btnPotvrdi);
            this.Controls.Add(this.btnIzlaz);
            this.Controls.Add(this.mKalendar);
            this.Controls.Add(this.gbPlacanje);
            this.Controls.Add(this.cbPlacanje);
            this.Controls.Add(this.pbSlika);
            this.Controls.Add(this.cbMemorija);
            this.Controls.Add(this.cbProcesor);
            this.Controls.Add(this.cbProizvodac);
            this.Controls.Add(this.lblMemorija);
            this.Controls.Add(this.lblProcesor);
            this.Controls.Add(this.lblProizvodac);
            this.Controls.Add(this.gbProizvodi);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.gbProizvodi.ResumeLayout(false);
            this.gbProizvodi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSlika)).EndInit();
            this.gbPlacanje.ResumeLayout(false);
            this.gbPlacanje.PerformLayout();
            this.gbOsobniPodaci.ResumeLayout(false);
            this.gbOsobniPodaci.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbProizvodi;
        private System.Windows.Forms.RadioButton rbGps;
        private System.Windows.Forms.RadioButton rbMobilni;
        private System.Windows.Forms.RadioButton rbLaptop;
        private System.Windows.Forms.RadioButton rbDesktop;
        private System.Windows.Forms.Label lblProizvodac;
        private System.Windows.Forms.Label lblProcesor;
        private System.Windows.Forms.Label lblMemorija;
        private System.Windows.Forms.ComboBox cbProizvodac;
        private System.Windows.Forms.ComboBox cbProcesor;
        private System.Windows.Forms.ComboBox cbMemorija;
        private System.Windows.Forms.PictureBox pbSlika;
        private System.Windows.Forms.CheckBox cbPlacanje;
        private System.Windows.Forms.GroupBox gbPlacanje;
        private System.Windows.Forms.CheckBox cbEuro;
        private System.Windows.Forms.CheckBox cbKuna;
        private System.Windows.Forms.GroupBox gbOsobniPodaci;
        private System.Windows.Forms.TextBox txtAdresa;
        private System.Windows.Forms.TextBox txtImePrezime;
        private System.Windows.Forms.Label lblGiro;
        private System.Windows.Forms.Label lblAdresa;
        private System.Windows.Forms.Label lblImePrezime;
        private System.Windows.Forms.ListBox lbKartice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MaskedTextBox mtbZiroRacun;
        private System.Windows.Forms.MonthCalendar mKalendar;
        private System.Windows.Forms.Button btnIzlaz;
        private System.Windows.Forms.Button btnPotvrdi;
    }
}

