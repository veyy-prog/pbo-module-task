using System;
namespace Sistem_Sekolah
{
    class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur) : base(nama, umur, "Bahasa Indonesia")
        {
        }
        public void MengajarBahasa()
        {
            Console.WriteLine($"{Nama} sedang mengajar Bahasa Indonesia.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang mengajar Bahasa.");
        }
    }
}
