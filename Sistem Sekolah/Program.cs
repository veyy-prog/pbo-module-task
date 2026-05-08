using System;
namespace Sistem_Sekolah
{
    class Program
    {
        static void Main(string[] args) {
            Sekolah sekolah = new Sekolah();
            SiswaSD siswaSD = new SiswaSD("Fuji Jember", 10, "5 SD");
            SiswaSMA siswaSMA = new SiswaSMA("Reza Arab", 18, "12 IPS");
            GuruMatematika guruMTK = new GuruMatematika("Pak Zar", 36);
            GuruBahasa guruBahasa = new GuruBahasa("Pak Yan", 40);

            sekolah.TambahOrang(siswaSD);
            sekolah.TambahOrang(siswaSMA);
            sekolah.TambahOrang(guruMTK);
            sekolah.TambahOrang(guruBahasa);

            sekolah.DaftarOrang();

            Orang orang1 = new SiswaSD("Kairi gantenk", 9, "3 SD");
            orang1.Aktivitas();

            siswaSD.Main();
            siswaSMA.UjianNasional();
            guruMTK.MengajarHitung();
            guruBahasa.MengajarBahasa();
        }
    }
}
