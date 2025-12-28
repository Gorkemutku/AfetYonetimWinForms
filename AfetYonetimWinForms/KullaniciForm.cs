using System;
using System.Windows.Forms;
using AfetYonetimWinForms.Abstract;
using AfetYonetimWinForms.Models;
using AfetYonetimWinForms.Services;
using System.Media;


namespace AfetYonetimWinForms.Forms
{
    public class KullaniciForm : Form
    {
        ListBox lstUyarilar;

        TextBox txtAd, txtKonum;
        ComboBox cmbAfet;

        public KullaniciForm()
        {
            Text = "Afet Bildirimi";
            Width = 400;
            Height = 300;

            txtAd = new TextBox
            {
                Top = 30,
                Left = 120,
                Width = 200
            };

            txtKonum = new TextBox
            {
                Top = 70,
                Left = 120,
                Width = 200
            };

            cmbAfet = new ComboBox
            {
                Top = 110,
                Left = 120,
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbAfet.Items.AddRange(new[] { "Deprem", "Sel", "Yangin" });

            var btn = new Button
            {
                Text = "Bildir",
                Top = 160,
                Left = 120,
                Width = 100
            };

            btn.Click += Bildir;

            Controls.Add(new Label { Text = "Ad:", Top = 30, Left = 20 });
            Controls.Add(txtAd);

            Controls.Add(new Label { Text = "Konum:", Top = 70, Left = 20 });
            Controls.Add(txtKonum);

            Controls.Add(new Label { Text = "Afet Türü:", Top = 110, Left = 20 });
            Controls.Add(cmbAfet);

            Controls.Add(btn);
            Controls.Add(new Label
            {
                Text = "Onaylı Afet Uyarıları:",
                Top = 190,
                Left = 20
            });

            lstUyarilar = new ListBox
            {
                Top = 210,
                Left = 20,
                Width = 340,
                Height = 70
            };

            Controls.Add(lstUyarilar);

            // onaylı afetleri yükle
            UyarilariYukle();
            Services.VeriDeposu.AfetOnaylandi += AfetOnaylandi;


        }
        

        void Bildir(object sender, EventArgs e)
        {
            if (cmbAfet.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen afet türü seçiniz");
                return;
            }

            Afet afet;

            if (cmbAfet.SelectedIndex == 0)
            {
                afet = new Deprem();
            }
            else if (cmbAfet.SelectedIndex == 1)
            {
                afet = new Sel();
            }
            else
            {
                afet = new Yangin();
            }


            afet.Konum = txtKonum.Text;
            afet.Tarih = DateTime.Now;

            VeriDeposu.Bildirimler.Add(new AfetBildirim
            {
                Bildiren = txtAd.Text,
                Afet = afet
            });

            MessageBox.Show("Bildirim admin onayına gönderildi");

            txtAd.Clear();
            txtKonum.Clear();
            cmbAfet.SelectedIndex = -1;
        }
        void UyarilariYukle()
        {
            lstUyarilar.Items.Clear();

            foreach (var b in VeriDeposu.Bildirimler)
            {
                if (b.Durum == Enums.BildirimDurumu.Onaylandi)
                {
                    lstUyarilar.Items.Add(b);
                }
            }
        }
        void AfetOnaylandi(Models.AfetBildirim b)
        {
            SystemSounds.Exclamation.Play();

            MessageBox.Show(
                $"⚠️ {b.Afet.Tur} UYARISI!\nKonum: {b.Afet.Konum}",
                "Afet Uyarısı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            UyarilariYukle();
        }


    }
}
