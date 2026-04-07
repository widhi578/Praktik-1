using System;
using System.Collections.Generic;
using System.Globalization;

// class transaksi
class Transaksi
{
    // property
    public string NamaPembeli { get; set; }
    public int TotalBelanja { get; set; }
    public int Diskon { get; set; }
    public int TotalBayar { get; set; }

    // method untuk menghitung diskon
    public int HitungDiskon(int totalBelanja)
    {
        if (totalBelanja >= 100000)
        {
            return totalBelanja * 10 / 100;
        }
        else if (totalBelanja >= 50000)
        {
            return totalBelanja * 5 / 100;
        }
        else
        {
            return 0;
        }
    }

    // method untuk menghitung total bayar
    public int HitungTotalBayar(int totalBelanja, int diskon)
    {
        return totalBelanja - diskon;
    }
}

class Program
{
    static void Main(string[] args)
    {
        do
        {
            // membuat objek dari class transaksi
            Transaksi transaksi = new Transaksi();

            // Input data transaksi
            Console.Write("Masukkan nama pembeli: ");
            transaksi.NamaPembeli = Console.ReadLine();

            Console.Write("Masukkan total belanja: ");
            transaksi.TotalBelanja = int.Parse(Console.ReadLine());

            // Hitung diskon
            transaksi.Diskon = transaksi.HitungDiskon(transaksi.TotalBelanja);

            // Hitung total bayar
            transaksi.TotalBayar = transaksi.HitungTotalBayar(transaksi.TotalBelanja, transaksi.Diskon);

            // Format rupiah
            CultureInfo culture = new CultureInfo("id-ID");

            // Output hasil transaksi
            Console.WriteLine("\n=== STRUK BELANJA ===");
            Console.WriteLine("Nama Pembeli: " + transaksi.NamaPembeli);
            Console.WriteLine("Total Belanja: " + transaksi.TotalBelanja.ToString("C", culture));
            Console.WriteLine("Diskon: " + transaksi.Diskon.ToString("C", culture));
            Console.WriteLine("Total Bayar: " + transaksi.TotalBayar.ToString("C", culture));

            Console.ReadLine();
            Console.Clear();
        } while (true);
    }
}