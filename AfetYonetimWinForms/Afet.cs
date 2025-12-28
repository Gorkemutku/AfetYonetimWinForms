using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AfetYonetimWinForms.Enums;

namespace AfetYonetimWinForms.Abstract
{
    public abstract class Afet
    {
        public string Konum { get; set; }
        public DateTime Tarih { get; set; }

        public abstract AfetTuru Tur { get; }
    }
}
