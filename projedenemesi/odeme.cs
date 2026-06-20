using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// admin girişi olarak kullanıcı adı "admin" şifre "Admin123*" girilebilir

//kullanıcı adı olarak "betul_demirok" şifre "Betul123*" veya "sudekpr" şifre "Sude123." kullanılabilir

namespace projedenemesi
{
    public partial class odeme : Form
    {
        long gelenTutar;
        DateTime gelenGiris, gelenCikis;
        int sAdet, aAdet, suAdet, kAdet;

        public odeme(long tutar, DateTime girisTarihi, DateTime cikisTarihi, int standart, int aile, int suit, int kral)
        {
            InitializeComponent();
            gelenTutar = tutar;
            gelenGiris = girisTarihi;
            gelenCikis = cikisTarihi;
            sAdet = standart;
            aAdet = aile;
            suAdet = suit;
            kAdet = kral;
        }

        private void odeme_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void odeme_Load(object sender, EventArgs e)
        {
            tutar.Text = gelenTutar.ToString("N0") + " ₺";
            comboBox1.Items.Clear();
            comboBox1.DrawMode = DrawMode.Normal;

            for (int i = 1; i <= 12; i++)
            {
                comboBox1.Items.Add(i.ToString("D2"));
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            int yil = Convert.ToInt32(txtYil.Text);
            int secilenAy = Convert.ToInt32(comboBox1.Text);

            if (string.IsNullOrWhiteSpace(txtKartSahibi.Text))
            {
                MessageBox.Show("Kart sahibi adı boş bırakılamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtKartNo.Text.Length != 16)
            {
                MessageBox.Show("Kart numarası 16 hane olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen son kullanma ayını seçiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (yil < 2026 || (yil == 2026 && secilenAy < 6))
            {
                MessageBox.Show("Kartınızın son kullanma tarihi geçerli değildir ! Lütfen geçerli bir kart giriniz.", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtYil.Text.Length != 4 && yil < 2026)
            {
                MessageBox.Show("!Geçerli bir yıl giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtCVV.Text.Length != 3)
            {
                MessageBox.Show("CVV 3 haneli olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KaydetVeEksilt();
        }

        private void KaydetVeEksilt()
        {
            string connStr = "Data Source=OtelDB.db;";

            using (SqliteConnection baglanti = new SqliteConnection(connStr))
            {
                try
                {
                    baglanti.Open();

                    if (sAdet > 0) RezervasyonKaydiAt(baglanti, "Standart", sAdet);
                    if (aAdet > 0) RezervasyonKaydiAt(baglanti, "Aile", aAdet);
                    if (suAdet > 0) RezervasyonKaydiAt(baglanti, "Suit", suAdet);
                    if (kAdet > 0) RezervasyonKaydiAt(baglanti, "Kral", kAdet);

                    MessageBox.Show("Rezervasyonunuz başarıyla oluşturuldu!\nOnaylandı ve odanız ayrıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Rezervasyon kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tutar_TextChanged(object sender, EventArgs e) { }

        private void RezervasyonKaydiAt(SqliteConnection bag, string odaTipi, int adet)
        {
            string sorgu = "INSERT INTO Rezervasyonlar (KullaniciAd, OdaTipi, GirisTarihi, CikisTarihi, OdaAdedi) " +
                           "VALUES (@ad, @tip, @giris, @cikis, @adet)";

            using (SqliteCommand komut = new SqliteCommand(sorgu, bag))
            {
                komut.Parameters.AddWithValue("@ad", giris.girisYapanIsim);
                komut.Parameters.AddWithValue("@tip", odaTipi);
                komut.Parameters.AddWithValue("@giris", gelenGiris.ToString("yyyy-MM-dd"));
                komut.Parameters.AddWithValue("@cikis", gelenCikis.ToString("yyyy-MM-dd"));
                komut.Parameters.AddWithValue("@adet", adet);

                komut.ExecuteNonQuery();
            }
        }
    }
}