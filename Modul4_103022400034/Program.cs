using System;
public class KodePaket
{
    private static Dictionary<string, string> tabel = new Dictionary<string, string>
    {
        {"Basic","P201" },{"Standard","P202"},{"Premium","P203"},{"Unlimited","P204"},
        {"Gaming","P205"},{"Streaming","P206"},{"Family","P207"},{"Business","P208"},{"Student","P209"},{"Traveler","P210"}
    };

    public static string getKodePaket(string paket)
    {
        if (tabel.ContainsKey(paket))
        {
            return tabel[paket];
        }
        else
        {
            return "data tidak ditemukan";
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Input nama paket : ");
        string paket=Console.ReadLine();
        Console.WriteLine($"Nama Paket : {paket}, Kode Paket : {KodePaket.getKodePaket(paket)}");

    }
}

