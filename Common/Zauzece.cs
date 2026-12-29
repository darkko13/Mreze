using System;
using System.Globalization;

namespace Common
{
    // Zadatak 3: objekat koji klijent popunjava i šalje serveru
    public class Zauzece
    {
        public const string FormatVremena = "yyyy-MM-dd HH:mm:ss";

        public int BrojParkinga { get; set; }
        public int BrojMesta { get; set; }
        public string VremeZauzimanja { get; set; }

        public DateTime VremeKaoDateTime()
        {
            return DateTime.ParseExact(VremeZauzimanja, FormatVremena, CultureInfo.InvariantCulture);
        }

        // Pretvara objekat u tekst za slanje: polja odvojena sa ';'
        public string Serijalizuj()
        {
            return string.Join(";", BrojParkinga, BrojMesta, VremeZauzimanja);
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

            z.VremeKaoDateTime(); // baca izuzetak ako vreme nije u dobrom formatu
            return z;
        }

        public override string ToString()
        {
            return $"Parking {BrojParkinga}, mesta: {BrojMesta}, vreme: {VremeZauzimanja}";
        }
    }
}
