using System;
using System.Collections.Generic;
using AfetYonetimWinForms.Models;

namespace AfetYonetimWinForms.Services
{
    public static class VeriDeposu
    {
        public static List<AfetBildirim> Bildirimler = new List<AfetBildirim>();

        // ANLIK UYARI EVENTİ
        public static event Action<AfetBildirim> AfetOnaylandi;

        public static void OnaylandiBildir(AfetBildirim b)
        {
            AfetOnaylandi?.Invoke(b);
        }
    }
}

