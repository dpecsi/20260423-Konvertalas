using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260423_Konvertalas
{
    public class ParkolasDij
    {
        string rendszám;
        int díj;

        public string Rendszám { get => rendszám; set => rendszám = value; }
        public int Díj { get => díj; set => díj = value; }

        public ParkolasDij(string rendszám, int díj)
        {
            this.rendszám = rendszám;
            this.díj = díj;
        }

        public override string ToString()
        {
            return $"{Rendszám};{Díj}";
        }

        public static void SaveToCsv(string fájl, List<ParkolasDij> parkolásDíjak)
        {
            List<string> lista =
            [
                "rendszam;dij", .. parkolásDíjak.Select(p => p.ToString())
            ];
            File.WriteAllLines(fájl, lista);
        }
    }
}
