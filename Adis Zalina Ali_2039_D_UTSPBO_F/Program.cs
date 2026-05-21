//Adis Zalina Ali_2039_D_UTSPBO_F

using System;
using OOPLib;
using System.Globalization;

namespace OOPLib
{
    public class PinjamBuku
    {
        private string namaAnggota { get; set; }
        private int idAnggota { get; set; }
        private string judulBuku { get; set; }
    };

    public void tampilInfo(string namaAnggota, int idAnggota, string judulBuku) //Kenapa tampilInfo nya merah?
    {
        Console.WriteLine($"Nama Anggota: {namaAnggota}");
        Console.WriteLine($"id Anggota: {idAnggota}");
        Console.WriteLine($"Judul Buku: {judulBuku}");
    }

    public class BukuReguler : PinjamBuku
    {
        public decimal biayaPerHari { get; set; }
        public int lamaHari { get; set; }
        public decimal total { get; set; }
        public BukuReguler (decimal biayaPerHari, int lamaHari, decimal total) : base()
        { 
            this.biayaPerHari = biayaPerHari;
            this.lamaHari = lamaHari;
            this.total = total;
        }

        public void biayaPinjam()
        {
            total = biayaPerHari * lamaHari;
            Console.WriteLine($"Total biaya peminjaman buku reguler adalah Rp {total}");
        }
    }

    public class BukuReferensi : PinjamBuku
    {
        private decimal lamaHari;

        public decimal biayaPerHari { get; set; }
        public decimal biayaAsuransi { get; set; }
        public decimal total { get; set; }
        public BukuReferensi(decimal biayaPerHari, decimal biayaAsuransi, decimal total) : base()
        {
            this.biayaPerHari = biayaPerHari;
            this.biayaAsuransi = biayaAsuransi;
            this.total = total;
        }
        public void biayaPinjam()
        {
            total = (biayaPerHari * lamaHari) + biayaAsuransi;
            Console.WriteLine($"Total biaya peminjaman buku referensi adalah Rp {total}");
        }
    };

    class Program
    {
        static void Main()
        {
        }
    }
    //jujur saja saya tiba-tiba lupa:( ini buat kayak nambahin data-datanya gimana ya... biar keluar outputnya
    //mohon maaf sebesar-besarnya kepada asprak karena tidak maksimal, saya juga gatau kenapa
    //bismillah
    //ini masih banyak kurangnya ya.. maaf..