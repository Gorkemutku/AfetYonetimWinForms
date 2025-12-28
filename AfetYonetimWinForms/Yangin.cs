using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AfetYonetimWinForms.Abstract;
using AfetYonetimWinForms.Enums;

namespace AfetYonetimWinForms.Models
{
    public class Yangin : Afet
    {
        public int Alan { get; set; }
        public override AfetTuru Tur => AfetTuru.Yangin;
    }
}

