using System;

namespace Sistem_Sekolah
{
    class Orang
    {
        public string Nama { get; set; }
        public int Umur { get; set; }
        public Orang (string nama, int umur)
        {
            Nama = nama;
            Umur = umur;
        }
        public virtual void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang beraktivitas.");
        }
        public void InfoOrang()
        {
            Console.WriteLine($"Nama : {Nama}");
            Console.WriteLine($"Umur : {Umur} tahun");
        }

    }
}
