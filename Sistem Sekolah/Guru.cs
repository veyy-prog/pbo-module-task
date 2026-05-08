using System;

namespace Sistem_Sekolah
{
   class Guru : Orang
    {
        public string MataPelajaran {  get; set; }
        public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
        {
            MataPelajaran = mataPelajaran;
        }
        public void Mengajar()
        {
            Console.WriteLine($"{Nama} sedang mengajar");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang mengajar {MataPelajaran} dan sangat membosankan.");
        }
    }
}
