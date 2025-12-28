using System;
using System.Windows.Forms;

namespace AfetYonetimWinForms.Forms
{
    public class AdminLoginForm : Form
    {
        TextBox txtKullanici;
        TextBox txtSifre;

        public AdminLoginForm()
        {
            Text = "Admin Girişi";
            Width = 300;
            Height = 200;

            Label lblK = new Label { Text = "Kullanıcı Adı:", Top = 30, Left = 20 };
            Label lblS = new Label { Text = "Şifre:", Top = 70, Left = 20 };

            txtKullanici = new TextBox { Top = 30, Left = 120, Width = 120 };
            txtSifre = new TextBox { Top = 70, Left = 120, Width = 120, PasswordChar = '*' };

            Button btnGiris = new Button
            {
                Text = "Giriş Yap",
                Top = 110,
                Left = 120,
                Width = 120
            };

            btnGiris.Click += GirisYap;

            Controls.Add(lblK);
            Controls.Add(lblS);
            Controls.Add(txtKullanici);
            Controls.Add(txtSifre);
            Controls.Add(btnGiris);
        }

        void GirisYap(object sender, EventArgs e)
        {
            if (txtKullanici.Text == "admin" && txtSifre.Text == "1234")
            {
                MessageBox.Show("Giriş başarılı");
                new AdminPanelForm().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre");
            }
        }
    }
}
