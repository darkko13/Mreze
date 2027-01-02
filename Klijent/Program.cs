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

            Console.WriteLine("\nPritisnite Enter za kraj.");
            Console.ReadLine();

            tcp.Close();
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
    }
}
