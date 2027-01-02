using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Common;

namespace Klijent
{
    class Program
    {
        const string SERVER_IP = "127.0.0.1";
        const int UDP_PORT = 50001;

        static Socket tcp;
        static byte[] buffer = new byte[4096];
        static List<int> mojiZahtevi = new List<int>();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // ---------- Zadatak 2: UDP prijava ----------
            Socket udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udp.ReceiveTimeout = 5000;
            EndPoint server = new IPEndPoint(IPAddress.Parse(SERVER_IP), UDP_PORT);
            udp.SendTo(Encoding.UTF8.GetBytes("PRIJAVA"), server);

            string odgovor;
            try
            {
                EndPoint od = new IPEndPoint(IPAddress.Any, 0);
                int n = udp.ReceiveFrom(buffer, ref od);
                odgovor = Encoding.UTF8.GetString(buffer, 0, n);
            }
            catch (SocketException)
            {
                Console.WriteLine("Server ne odgovara. Proverite da li je pokrenut.");
                Console.ReadKey();
                return;
            }
            udp.Close();

            // odgovor: "TCP:ip:port"
            string[] d = odgovor.Split(':');
            string tcpIp = d[1];
            int tcpPort = int.Parse(d[2]);
            Console.WriteLine($"Prijava uspešna. TCP utičnica servera: {tcpIp}:{tcpPort}");

            tcp = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            tcp.Connect(new IPEndPoint(IPAddress.Parse(tcpIp), tcpPort));

            IspisiStanje(Primi());

            // ---------- Meni ----------
            try
            {
                while (true)
                {
                    Console.WriteLine("\n1 - Zauzmi mesta");
                    Console.WriteLine("2 - Oslobodi mesta");
                    Console.WriteLine("3 - Stanje parkinga");
                    Console.WriteLine("4 - Moji zahtevi");
                    Console.WriteLine("0 - Izlaz");
                    Console.Write("Izbor: ");
                    string izbor = Console.ReadLine();

                    if (izbor == "1") Zauzmi();
                    else if (izbor == "2") Oslobodi();
                    else if (izbor == "3") { Posalji("STANJE"); IspisiStanje(Primi()); }
                    else if (izbor == "4") Console.WriteLine(mojiZahtevi.Count == 0 ? "Nemate aktivnih zahteva." : "Aktivni zahtevi: " + string.Join(", ", mojiZahtevi));
                    else if (izbor == "0") break;
                    else Console.WriteLine("Nepoznata opcija.");
                }
            }
            catch (SocketException)
            {
                Console.WriteLine("Veza sa serverom je prekinuta.");
            }

            tcp.Close();
        }

        // Zadatak 3 (+ 7)
        static void Zauzmi()
        {
            Zauzece z = new Zauzece
            {
                BrojParkinga = UnosInt("Broj parkinga: "),
                BrojMesta = UnosInt("Broj mesta: "),
                VremeZauzimanja = DateTime.Now.ToString(Zauzece.FormatVremena, CultureInfo.InvariantCulture)
            };

            // Zadatak 7: podaci o automobilu samo ako se zauzima jedno mesto
            if (z.BrojMesta == 1)
            {
                Console.Write("Želite li da unesete podatke o automobilu? (d/n): ");
                if ((Console.ReadLine() ?? "").Trim().ToLower() == "d")
                {
                    Console.Write("Proizvođač: "); z.Proizvodjac = Console.ReadLine();
                    Console.Write("Model: "); z.Model = Console.ReadLine();
                    Console.Write("Boja: "); z.Boja = Console.ReadLine();
                    Console.Write("Registarski broj: "); z.Registracija = Console.ReadLine();
                }
            }

            Posalji("ZAUZMI|" + z.Serijalizuj());
            string[] odg = Primi().Split('|');

            if (odg[0] == "OK")
            {
                int id = int.Parse(odg[1]);
                int zauzeto = int.Parse(odg[2]);
                int trazeno = int.Parse(odg[3]);
                mojiZahtevi.Add(id);

                if (zauzeto < trazeno)
                    Console.WriteLine($"Nije bilo dovoljno mesta. Zauzeto je {zauzeto} od traženih {trazeno}.");
                else
                    Console.WriteLine($"Zauzeto {zauzeto} mesta.");
                Console.WriteLine($"Broj vašeg zahteva: {id}");
            }
            else
            {
                Console.WriteLine("Greška: " + odg[1]);
            }
        }

        // Zadatak 3 i 5
        static void Oslobodi()
        {
            if (mojiZahtevi.Count == 0)
            {
                Console.WriteLine("Nemate aktivnih zahteva.");
                return;
            }

            Console.WriteLine("Vaši zahtevi: " + string.Join(", ", mojiZahtevi));
            int id = UnosInt("Broj zahteva za oslobađanje: ");

            Posalji($"Oslobađam: {id}");
            string[] odg = Primi().Split('|');

            if (odg[0] == "RACUN")
            {
                Console.WriteLine("\n----- RAČUN -----");
                Console.WriteLine($"Zahtev:        {odg[1]}");
                Console.WriteLine($"Započetih sati: {odg[2]}");
                Console.WriteLine($"Broj vozila:   {odg[3]}");
                Console.WriteLine($"Ukupno:        {odg[4]} din");
                Console.Write("Pritisnite Enter za potvrdu...");
                Console.ReadLine();

                Posalji("POTVRDA|" + odg[1]);
                mojiZahtevi.Remove(int.Parse(odg[1]));
                Console.WriteLine("Račun potvrđen, zahtev obrisan.");
            }
            else
            {
                Console.WriteLine("Greška: " + odg[1]);
            }
        }

        static void IspisiStanje(string poruka)
        {
            Console.WriteLine("\n===== STANJE PARKINGA =====");
            Console.WriteLine(poruka.Replace("STANJE|", ""));
        }

        static void Posalji(string poruka)
        {
            tcp.Send(Encoding.UTF8.GetBytes(poruka));
        }

        static string Primi()
        {
            int n = tcp.Receive(buffer);
            if (n == 0) throw new SocketException();
            return Encoding.UTF8.GetString(buffer, 0, n);
        }

        static int UnosInt(string poruka)
        {
            while (true)
            {
                Console.Write(poruka);
                int x;
                if (int.TryParse(Console.ReadLine(), out x))
                    return x;
                Console.WriteLine("Unesite ceo broj.");
            }
        }
    }
}
