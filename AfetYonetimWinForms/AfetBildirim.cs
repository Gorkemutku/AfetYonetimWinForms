using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AfetYonetimWinForms.Abstract;
using AfetYonetimWinForms.Enums;
using AfetYonetimWinForms.Interfaces;

namespace AfetYonetimWinForms.Models
{
    public class AfetBildirim : IOnaylanabilir
    {
        public string Bildiren { get; set; }
        public Afet Afet { get; set; }
        public BildirimDurumu Durum { get; private set; } = BildirimDurumu.OnayBekliyor;

        public void Onayla()
        {
            Durum = Enums.BildirimDurumu.Onaylandi;
            Services.VeriDeposu.OnaylandiBildir(this);
        }

        public void Reddet() => Durum = BildirimDurumu.Reddedildi;

        public override string ToString()
        {
            return $"⚠️ {Afet.Tur} UYARISI - {Afet.Konum} ({Afet.Tarih})";
        }



    }


}

