using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AfetYonetimWinForms.Abstract;
using AfetYonetimWinForms.Enums;

namespace AfetYonetimWinForms.Models
{
    public class Sel : Afet
    {
        public int SuSeviyesi { get; set; }
        public override AfetTuru Tur => AfetTuru.Sel;
    }
}
