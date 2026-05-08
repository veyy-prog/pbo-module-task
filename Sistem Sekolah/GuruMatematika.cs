using System;

namespace Sistem_Sekolah
{
    class GuruMatematika : Guru
    {
    public GuruMatematika(string nama, int umur) : base(nama, umur, "Matematika")
    {
    }

    public void MengajarHitung()
        {
            Console.WriteLine($"{Nama} mengajar berhitung.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang mengajar Matematika.");
        }
    }
}
