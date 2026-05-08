using System;

namespace Sistem_Sekolah
{
    class SiswaSD : Siswa
    {
        public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas)
        {
        }
        public void Main()
        {
            Console.WriteLine($"{Nama} sedang bermain.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} belajar sambil bermain.");
        }
    }
}
