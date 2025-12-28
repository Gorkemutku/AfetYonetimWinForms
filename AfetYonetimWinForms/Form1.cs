using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AfetYonetimWinForms.Forms;

namespace AfetYonetimWinForms
{
    public class Form1 : Form
    {
        public Form1()
        {
            Text = "Afet Yönetim Sistemi";
            Width = 400;
            Height = 300;

            var lbl = new Label
            {
                Text = "AFET YÖNETİM SİSTEMİ",
                AutoSize = true,
                Top = 30,
                Left = 80
            };

            var btnKullanici = new Button
            {
                Text = "Kullanıcı Girişi",
                Top = 80,
                Left = 120,
                Width = 150
            };

            var btnAdmin = new Button
            {
                Text = "Admin Girişi",
                Top = 130,
                Left = 120,
                Width = 150
            };

            btnKullanici.Click += (s, e) => new KullaniciForm().Show();
            btnAdmin.Click += (s, e) => new AdminLoginForm().Show();

            Controls.Add(lbl);
            Controls.Add(btnKullanici);
            Controls.Add(btnAdmin);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

