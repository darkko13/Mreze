using System;
using System.Globalization;

namespace Common
{
    // Zadatak 3 (+ zadatak 7): objekat koji klijent popunjava i šalje serveru
    public class Zauzece
    {
        public const string FormatVremena = "yyyy-MM-dd HH:mm:ss";

        public int BrojParkinga { get; set; }
        public int BrojMesta { get; set; }
        public string VremeZauzimanja { get; set; }

        // Zadatak 7 - popunjava se samo kada se zauzima jedno mesto
        public string Proizvodjac { get; set; } = "";
        public string Model { get; set; } = "";
        public string Boja { get; set; } = "";
        public string Registracija { get; set; } = "";

        public bool ImaPodatkeOAutomobilu
        {
            get { return !string.IsNullOrWhiteSpace(Registracija); }
        }

        public DateTime VremeKaoDateTime()
        {
            return DateTime.ParseExact(VremeZauzimanja, FormatVremena, CultureInfo.InvariantCulture);
        }

        // Pretvara objekat u tekst za slanje: polja odvojena sa ';'
        public string Serijalizuj()
        {
            return string.Join(";",
                BrojParkinga, BrojMesta, VremeZauzimanja,
                Ocisti(Proizvodjac), Ocisti(Model), Ocisti(Boja), Ocisti(Registracija));
        }

        public static Zauzece Deserijalizuj(string tekst)
        {
            string[] d = tekst.Split(';');
            if (d.Length < 3)
                throw new FormatException("Neispravan format zauzeca.");

            Zauzece z = new Zauzece
            {
                BrojParkinga = int.Parse(d[0]),
                BrojMesta = int.Parse(d[1]),
                VremeZauzimanja = d[2]
            };

            if (d.Length >= 7)
            {
                z.Proizvodjac = d[3];
                z.Model = d[4];
                z.Boja = d[5];
                z.Registracija = d[6];
            }

            z.VremeKaoDateTime(); // baca izuzetak ako vreme nije u dobrom formatu
            return z;
        }

        // Uklanja separatore iz teksta koji unosi korisnik
        private static string Ocisti(string s)
        {
            return (s ?? "").Replace(";", ",").Replace("|", "/");
        }

        public override string ToString()
        {
            string tekst = $"Parking {BrojParkinga}, mesta: {BrojMesta}, vreme: {VremeZauzimanja}";
            if (ImaPodatkeOAutomobilu)
                tekst += $", auto: {Proizvodjac} {Model}, {Boja}, tablice {Registracija}";
            return tekst;
        }
    }
}
