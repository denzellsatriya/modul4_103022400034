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

public class MesinKopi
{
    enum State { Off, Standby, Brewing, Maintenance };
    public void Run()
    {
        State state = State.Off;
        Console.WriteLine("Mesin Off");
        bool programRunning = true;
        while (programRunning)
        {
            Console.WriteLine("\nInput Perintah : (standby / off / brew / maintain / exit)");
            string command = Console.ReadLine();
            
            if (command == "exit")
            {
                break;
            }
            switch (state)
            {
                case State.Off:
                    if (command == "standby")
                    {
                        state = State.Standby;
                        Console.WriteLine("Mesin Off berubah menjadi Standby");
                    }
                    else
                    {
                        state = State.Off;
                    }
                    break;

                case State.Standby:
                    if (command == "brew")
                    {
                        state = State.Brewing;
                        Console.WriteLine("Mesin standby berubah menjadi Brewing");
                    }
                    else if (command == "maintain")
                    {
                        state = State.Maintenance;
                        Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
                    }
                    else if (command == "off")
                    {
                        state = State.Off;
                        Console.WriteLine("Mesin Standby berubah menjadi Off");
                    }
                    else
                    {
                        state = State.Standby;
                    }
                    break;

                case State.Brewing:
                    if (command == "standby")
                    {
                        state = State.Standby;
                        Console.WriteLine("Mesin Brewing berubah menjadi Standby");
                    }
                    else
                    {
                        state = State.Brewing;
                    }
                    break;

                case State.Maintenance:
                    if (command == "standby")
                    {
                        state = State.Standby;
                        Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
                    }
                    else
                    {
                        state = State.Maintenance;
                    }
                    break;

                default:
                    Console.WriteLine("Perubahan state tidak valid");
                    break;
            }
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

        Console.WriteLine("\n\nMESIN KOPI : ");
        MesinKopi kopi=new MesinKopi();
        kopi.Run();
    }
}

