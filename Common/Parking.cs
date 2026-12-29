using System;

namespace Common
{
    // Zadatak 2: podaci o jednom parkingu koje server unosi na početku
    public class Parking
    {
        public int Broj { get; set; }
        public int UkupnoMesta { get; set; }
        public int Zauzeto { get; set; }
        public double CenaPoSatu { get; set; }

        public int Slobodno
        {
            get { return UkupnoMesta - Zauzeto; }
        }

        public override string ToString()
        {
            return $"Parking {Broj}: zauzeto {Zauzeto}/{UkupnoMesta}, slobodno {Slobodno}, cena {CenaPoSatu} din/h";
        }
    }
}
