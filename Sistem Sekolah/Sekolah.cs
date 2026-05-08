using System;
using System.Collections.Generic;

namespace Sistem_Sekolah
{
    class Sekolah
    {
        private List<Orang>daftarOrang = new List<Orang> ();
        public void TambahOrang(Orang orang)
        {
            daftarOrang.Add (orang);
        }
        public void DaftarOrang()
        {
            foreach (Orang orang in daftarOrang)
            {
                orang.InfoOrang();
                orang.Aktivitas();
                Console.WriteLine();
            }
        }
    }
}
