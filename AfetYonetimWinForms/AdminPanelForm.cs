using System;
using System.Windows.Forms;
using AfetYonetimWinForms.Services;
using AfetYonetimWinForms.Models;
using AfetYonetimWinForms.Enums;

namespace AfetYonetimWinForms.Forms
{
    public class AdminPanelForm : Form
    {
        ListBox list;

        public AdminPanelForm()
        {
            Text = "Admin Paneli";
            Width = 400;
            Height = 300;

            list = new ListBox
            {
                Top = 20,
                Left = 20,
                Width = 340,
                Height = 150
            };

            var btnOnay = new Button
            {
                Text = "Onayla",
                Top = 180,
                Left = 50
            };

            var btnRed = new Button
            {
                Text = "Reddet",
                Top = 180,
                Left = 200
            };

            btnOnay.Click += (s, e) =>
            {
                if (list.SelectedItem is AfetBildirim b)
                {
                    b.Onayla();
                    Yenile();
                }
            };

            btnRed.Click += (s, e) =>
            {
                if (list.SelectedItem is AfetBildirim b)
                {
                    b.Reddet();
                    Yenile();
                }
            };

            Controls.Add(list);
            Controls.Add(btnOnay);
            Controls.Add(btnRed);

            Yenile();
        }

        void Yenile()
        {
            list.Items.Clear();

            foreach (var b in VeriDeposu.Bildirimler)
            {
                if (b.Durum == BildirimDurumu.OnayBekliyor)
                    list.Items.Add(b);
            }
        }
    }
}
