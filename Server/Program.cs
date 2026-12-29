using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Common;

namespace Server
{
    class Program
    {
        const string SERVER_IP = "127.0.0.1"; // promeniti u IP računara ako klijenti nisu na istoj mašini
        const int UDP_PORT = 50001;
        const int TCP_PORT = 50002;

        static Dictionary<int, Parking> parkinzi = new Dictionary<int, Parking>();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Zadatak 2: unos parkinga
            UnosParkinga();

            // UDP utičnica za prijavu klijenata
            Socket udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udp.Bind(new IPEndPoint(IPAddress.Any, UDP_PORT));

            // TCP utičnica za rad sa klijentom
            Socket tcpListen = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            tcpListen.Bind(new IPEndPoint(IPAddress.Any, TCP_PORT));
            tcpListen.Listen(10);

            byte[] buffer = new byte[4096];

            Console.WriteLine($"\nServer pokrenut. Čekam prijavu klijenta na UDP portu {UDP_PORT}...");
            while (!ObradiUdp(udp, buffer)) { }

            Socket klijent = tcpListen.Accept();
            Console.WriteLine($"[TCP] Povezan klijent {klijent.RemoteEndPoint}");
            Posalji(klijent, StanjeParkinga()); // šalje se stanje parkinga

            Console.WriteLine("Pritisnite Enter za kraj rada servera.");
            Console.ReadLine();

            klijent.Close();
            tcpListen.Close();
            udp.Close();
        }

        // ================== UDP ==================
        // Vraća true ako je stigla ispravna prijava
        static bool ObradiUdp(Socket udp, byte[] buffer)
        {
            EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
            int n;
            try { n = udp.ReceiveFrom(buffer, ref posiljalac); }
            catch (SocketException) { return false; }

            string poruka = Encoding.UTF8.GetString(buffer, 0, n);
            if (poruka != "PRIJAVA")
                return false;

            // Klijent dobija IP i port TCP utičnice
            string odgovor = $"TCP:{SERVER_IP}:{TCP_PORT}";
            udp.SendTo(Encoding.UTF8.GetBytes(odgovor), posiljalac);
            Console.WriteLine($"[UDP] Prijava klijenta {posiljalac}, poslato: {odgovor}");
            return true;
        }

        static string StanjeParkinga()
        {
            return "STANJE|" + string.Join("\n", parkinzi.Values.Select(p => p.ToString()));
        }

        static void Posalji(Socket s, string poruka)
        {
            try { s.Send(Encoding.UTF8.GetBytes(poruka)); }
            catch (SocketException) { Console.WriteLine("[!] Slanje nije uspelo."); }
        }

        // ================== Unos ==================
        static void UnosParkinga()
        {
            int broj = UnosInt("Broj parkinga kojima upravlja server: ", 1, 100);
            for (int i = 1; i <= broj; i++)
            {
                Console.WriteLine($"\n--- Parking {i} ---");
                Parking p = new Parking { Broj = i };
                p.UkupnoMesta = UnosInt("Ukupan broj mesta: ", 1, 100000);
                p.Zauzeto = UnosInt("Broj zauzetih mesta: ", 0, p.UkupnoMesta);
                p.CenaPoSatu = UnosDouble("Cena po satu (din): ");
                parkinzi[i] = p;
            }
        }

        static int UnosInt(string poruka, int min, int max)
        {
            while (true)
            {
                Console.Write(poruka);
                int x;
                if (int.TryParse(Console.ReadLine(), out x) && x >= min && x <= max)
                    return x;
                Console.WriteLine($"Unesite ceo broj od {min} do {max}.");
            }
        }

        static double UnosDouble(string poruka)
        {
            while (true)
            {
                Console.Write(poruka);
                string unos = (Console.ReadLine() ?? "").Replace(',', '.');
                double x;
                if (double.TryParse(unos, NumberStyles.Float, CultureInfo.InvariantCulture, out x) && x > 0)
                    return x;
                Console.WriteLine("Unesite pozitivan broj.");
            }
        }
    }
}
