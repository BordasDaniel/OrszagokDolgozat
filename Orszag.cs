using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrszagokDolgozat
{
    public class Orszag
    {
        public string OrszagNev { get; set; }
        public int Nepesseg { get; set; }
        public string Kontinens { get; set; }

        public Orszag(string orszagNev, int nepesseg, string kontinens)
        {
            OrszagNev = orszagNev;
            Nepesseg = nepesseg;
            Kontinens = kontinens;
        }

        public Orszag(string[] adatok)
        {
            OrszagNev = adatok[0];
            Nepesseg = int.Parse(adatok[1]);
            Kontinens = adatok[2];
        }

        public override string ToString()
        {
            return $"{OrszagNev} - {Nepesseg} - {Kontinens}";
        }
    }
}
