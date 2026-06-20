using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

// admin girişi olarak kullanıcı adı "admin" şifre "Admin123*" girilebilir
//kullanıcı adı olarak "betul_demirok" şifre "Betul123*" veya "sudekpr" şifre "Sude123." kullanılabilir

namespace projedenemesi
{
    public partial class giris : Form
    {
        public static string girisYapanIsim = "";

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;
        public Form geriDonulecekForm;

        public giris(Form cagiranForm = null)
        {
            InitializeComponent();
            geriDonulecekForm = cagiranForm;
            YazilariHazirla();
        }

        private void YazilariHazirla()
        {
            SendMessage(txtAd.Handle, EM_SETCUEBANNER, 0, "Adınız");
            SendMessage(txtSoyad.Handle, EM_SETCUEBANNER, 0, "Soyadınız");
            SendMessage(txtEposta.Handle, EM_SETCUEBANNER, 0, "E-posta Adresiniz");
            SendMessage(txtKullaniciAdi.Handle, EM_SETCUEBANNER, 0, "Kullanıcı Adı Belirleyin");
            SendMessage(txtTelefon.Handle, EM_SETCUEBANNER, 0, "Telefon Numaranız");
            SendMessage(txtSifre.Handle, EM_SETCUEBANNER, 0, "Şifre");
            SendMessage(txtSifreTekrar.Handle, EM_SETCUEBANNER, 0, "Şifre Tekrar");

            txtSifre.UseSystemPasswordChar = false;
            txtSifreTekrar.UseSystemPasswordChar = false;
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            if (geriDonulecekForm != null)
            {
                geriDonulecekForm.Show();
            }
            else
            {
                Form1 anasayfa = new Form1();
                anasayfa.Show();
            }
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void checkBox2_CheckedChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox5.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void giris_Load(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            kayit.Visible = true;
            kayit.BringToFront();
            pnlgiris.Visible = false;
        }

        private void textBox7_TextChanged(object sender, EventArgs e) { }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox4.Text) || string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını boş bırakmayın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=OtelDB.db;";
            string sorgu = "SELECT Ad FROM OtelKullanicilari WHERE KullaniciAdi=@kadi AND Sifre=@sifre";

            using (SqliteConnection baglanti = new SqliteConnection(connectionString))
            {
                SqliteCommand komut = new SqliteCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@kadi", textBox4.Text.Trim());
                komut.Parameters.AddWithValue("@sifre", textBox5.Text);

                try
                {
                    baglanti.Open();
                    object sonuc = komut.ExecuteScalar();

                    if (sonuc != null)
                    {
                        girisYapanIsim = sonuc.ToString();
                        MessageBox.Show($"Giriş Başarılı! Hoş geldiniz, {girisYapanIsim}", "Lumina Hotel", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;

                        if (geriDonulecekForm != null)
                        {
                            this.Close();
                        }
                        else
                        {
                            Form1 anaSayfa = new Form1();
                            anaSayfa.Show();
                            this.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e) { }
        private void kayit_Paint(object sender, PaintEventArgs e) { }
        private void textBox9_TextChanged(object sender, EventArgs e) { }
        private void textBox10_TextChanged(object sender, EventArgs e) { }
        private void textBox11_TextChanged(object sender, EventArgs e) { }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {
            if (!checkBox3.Checked)
            {
                txtSifre.UseSystemPasswordChar = txtSifre.Text.Length > 0;
            }
        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {
            if (!checkBox3.Checked)
            {
                txtSifreTekrar.UseSystemPasswordChar = txtSifreTekrar.Text.Length > 0;
            }
        }

        private void textBox14_TextChanged(object sender, EventArgs e) { }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtEposta.Text) || string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtAd.Text.Contains(" ") || txtSoyad.Text.Contains(" ") || txtEposta.Text.Contains(" ") ||
                txtKullaniciAdi.Text.Contains(" ") || txtTelefon.Text.Contains(" ") || txtSifre.Text.Contains(" "))
            {
                MessageBox.Show("Alanlar boşluk karakteri içeremez!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtAd.Text.Length < 3 || txtSoyad.Text.Length < 3)
            {
                MessageBox.Show("İsim ve soyisim en az 3 karakter olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtAd.Text.Any(char.IsDigit) || txtSoyad.Text.Any(char.IsDigit))
            {
                MessageBox.Show("İsim ve soyisim rakam içeremez!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!txtEposta.Text.Contains("@"))
            {
                MessageBox.Show("Geçerli bir e-posta adresi giriniz (@ işareti bulunmalı)!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtKullaniciAdi.Text.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtTelefon.Text.Length != 10 || !txtTelefon.Text.All(char.IsDigit))
            {
                MessageBox.Show("Telefon numarası tam 10 haneli ve sadece rakamlardan oluşmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtSifre.Text.Length < 3)
            {
                MessageBox.Show("Şifre en az 3 karakter olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool hasDigit = txtSifre.Text.Any(char.IsDigit);
            bool hasSymbol = txtSifre.Text.Any(char.IsPunctuation) || txtSifre.Text.Any(char.IsSymbol);

            if (!hasDigit || !hasSymbol)
            {
                MessageBox.Show("Şifre en az bir rakam ve bir simge içermelidir!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler birbiriyle uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string connectionString = "Data Source=OtelDB.db;";
            string eklemeSorgusu = "INSERT INTO OtelKullanicilari (Ad, Soyad, Eposta, KullaniciAdi, Telefon, Sifre) VALUES (@ad, @soyad, @eposta, @kadi, @tel, @sifre)";

            using (SqliteConnection baglanti = new SqliteConnection(connectionString))
            {
                SqliteCommand komut = new SqliteCommand(eklemeSorgusu, baglanti);
                komut.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                komut.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                komut.Parameters.AddWithValue("@eposta", txtEposta.Text.Trim());
                komut.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
                komut.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                komut.Parameters.AddWithValue("@sifre", txtSifre.Text);

                try
                {
                    baglanti.Open();
                    int etkilenenSatir = komut.ExecuteNonQuery();

                    if (etkilenenSatir > 0)
                    {
                        MessageBox.Show("Kayıt Başarılı! Şimdi giriş yapabilirsiniz.", "Lumina Hotel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TemizleVeDon();
                    }
                    else
                    {
                        MessageBox.Show("Kayıt oluşturulamadı, lütfen bilgileri kontrol edin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
        }

        private void TemizleVeDon()
        {
            foreach (Control c in kayit.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = string.Empty;
                }
            }

            kayit.Visible = false;
            pnlgiris.Visible = true;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            bool sifreGoster = checkBox3.Checked;

            if (sifreGoster)
                txtSifre.UseSystemPasswordChar = false;
            else
                txtSifre.UseSystemPasswordChar = txtSifre.Text.Length > 0;

            if (sifreGoster)
                txtSifreTekrar.UseSystemPasswordChar = false;
            else
                txtSifreTekrar.UseSystemPasswordChar = txtSifreTekrar.Text.Length > 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            admin.Visible = true;
            admin.BringToFront();
            pnlgiris.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox8_TextChanged_1(object sender, EventArgs e) { }

        private void textBox9_TextChanged_1(object sender, EventArgs e)
        {
            if (!checkBox4.Checked && textBox9.Text.Length > 0)
            {
                textBox9.UseSystemPasswordChar = true;
            }
            else if (textBox9.Text.Length == 0)
            {
                textBox9.UseSystemPasswordChar = false;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox8.Text) || string.IsNullOrWhiteSpace(textBox9.Text))
            {
                MessageBox.Show("Lütfen admin kullanıcı adı ve şifre alanlarını boş bırakmayın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textBox8.Text.Trim() == "admin" && textBox9.Text == "Admin123*")
            {
                girisYapanIsim = "Admin";
                MessageBox.Show("Admin girişi başarıyla yapıldı!", "Lumina Hotel - Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;

                if (geriDonulecekForm != null)
                {
                    this.Close();
                }
                else
                {
                    Form1 anaSayfa = new Form1();
                    anaSayfa.Show();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Hatalı admin bilgileri! Başka şekillerde giriş yapılamaz.", "Yetkisiz Erişim", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            textBox9.UseSystemPasswordChar = !checkBox4.Checked;
            textBox9.Invalidate();
            textBox9.Update();
        }

        private void admin_Paint(object sender, PaintEventArgs e) { }
    }
}