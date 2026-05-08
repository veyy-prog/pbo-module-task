using System;

namespace Sistem_Sekolah
{
    class Siswa : Orang
    {
        public string Kelas { get; set; }
        public Siswa(string nama, int umur, string kelas) : base(nama,umur)
        {
            Kelas = kelas;
        }
        public void Belajar()
        {
            Console.WriteLine($"{Nama} sedang belajar cuyy.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang belajar di kamar mandi");
        }

    }
}
