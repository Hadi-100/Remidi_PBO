using System;
using System.Collections.Generic;

namespace OOPPark
{
    public abstract class TiketWisata
    {
        // Encapsulation
        private string namaPengunjung;
        private string idTiket;
        private string wahanaUtama;

        public string NamaPengunjung
        {
            get { return namaPengunjung; }
            set { namaPengunjung = value; }
        }

        public string IdTiket
        {
            get { return idTiket; }
            set { idTiket = value; }
        }

        public string WahanaUtama
        {
            get { return wahanaUtama; }
            set { wahanaUtama = value; }
        }


        public TiketWisata(string nama, string id, string wahana)
        {
            NamaPengunjung = nama;
            IdTiket = id;
            WahanaUtama = wahana;
        }


        public void TampilInfo()
        {
            Console.WriteLine($"Pengunjung: {NamaPengunjung} | Tiket: {IdTiket} | Wahana: {WahanaUtama}");
        }

        public abstract double HitungTotalTiket();
    }

    // =======================
    // INHERITANCE
    // =======================
    public class TiketWeekday : TiketWisata
    {
        public int JumlahTiket;
        public double HargaMasuk; 

        public TiketWeekday(string nama, string id, string wahana, int jumlah, double hargaMasuk) : base(nama, id, wahana)
        {
            JumlahTiket = jumlah;
            HargaMasuk = hargaMasuk;
        }

        // Polymorphism
        public override double HitungTotalTiket()
        {
            return JumlahTiket * HargaMasuk;
        }
    }

    public class TiketWeekend : TiketWisata
    {
        public int JumlahTiket;
        public double HargaMasuk;
        public double BiayaTerusanWahana;

        public TiketWeekend(string nama, string id, string wahana, int jumlah, double hargaMasuk, double biayaTerusan) : base(nama, id, wahana)
        {
            JumlahTiket = jumlah;
            HargaMasuk = hargaMasuk;
            BiayaTerusanWahana = biayaTerusan;
        }

        // Polymorphism
        public override double HitungTotalTiket()
        {
            return (JumlahTiket * HargaMasuk) + BiayaTerusanWahana;
        }
    }

    // =======================
    // COMPOSITION (Optional)
    // =======================
    public class RiwayatKunjungan
    {
        public string JenisTiket;
        public int JumlahTiket;
        public DateTime TanggalKunjungan;

        private List<RiwayatKunjungan> daftarKunjungan =
            new List<RiwayatKunjungan>();

        public void TambahKunjungan(
            string jenis,
            int jumlah,
            DateTime tanggal)
        {
            daftarKunjungan.Add(new RiwayatKunjungan
            {
                JenisTiket = jenis,
                JumlahTiket = jumlah,
                TanggalKunjungan = tanggal
            });
        }

        public void CetakRiwayat()
        {
            int no = 1;
            foreach (var item in daftarKunjungan)
            {
                Console.WriteLine(
                    $"{no}. {item.JenisTiket} | {item.JumlahTiket} tiket | {item.TanggalKunjungan:dd-MM-yyyy}");
                no++;
            }
        }
    }

    // =======================
    // MAIN PROGRAM
    // =======================
    class Program
    {
        static void Main(string[] args)
        {

            TiketWisata tiket = new TiketWeekend(
                "Feri",
                "TW001",
                "Roller Coaster",
                4,
                50000,
                25000);

            tiket.TampilInfo();

            Console.WriteLine($"Total Tiket: Rp {tiket.HitungTotalTiket()}");

            RiwayatKunjungan riwayat = new RiwayatKunjungan();

            riwayat.TambahKunjungan(
                "Weekend",
                4,
                new DateTime(2025, 10, 18));

            riwayat.CetakRiwayat();

            Console.ReadKey();
        }
    }
}