using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260423_Konvertalas
{
    public class ParkolasLog
    {
        string rendszám;
        string ügyfélTípus;
        DateTime behajtás;
        DateTime kihajtás;
        (double nappal, double éjszaka) parkolásIdő;

        public string Rendszám { get => rendszám; set => rendszám = value; }
        public string ÜgyfélTípus { get => ügyfélTípus; set => ügyfélTípus = value; }
        public DateTime Behajtás { get => behajtás; set => behajtás = value; }
        public DateTime Kihajtás { get => kihajtás; set => kihajtás = value; }

        public int MegkezdettÓraNappal
        {
            get
            {
                return (int)Math.Ceiling(parkolásIdő.nappal / 60.0);
            }
        }

        public int MegkezdettÓraÉjszaka
        {
            get
            {
                return (int)Math.Ceiling(parkolásIdő.éjszaka / 60.0);
            }
        }

        public ParkolasLog(string sor)
        {
            string[] adatsor = sor.Trim().Split(';');
            Rendszám = adatsor[0];
            ÜgyfélTípus = adatsor[1];
            Behajtás = DateTime.Parse(adatsor[2]);
            Kihajtás = DateTime.Parse(adatsor[3]);
            parkolásIdő = SzamolIdoIntervallumot();
        }

        public static IEnumerable<ParkolasLog> LoadFromTxt(string fájl)
        {
            foreach (string sor in File.ReadAllLines(fájl).Skip(1))
            {
                yield return new ParkolasLog(sor);
            }
        }

        public (double nappal, double éjszaka) SzamolIdoIntervallumot()
        {
            double nappalPercek = 0;
            double éjszakaPercek = 0;

            DateTime segéd = Behajtás;
            if(ÜgyfélTípus == "Lakossagi")
            {
                segéd = segéd.AddMinutes(30);
            }
            // Perc alapú léptetés a pontosság érdekében
            while (segéd < Kihajtás)
            {
                int óra = segéd.Hour;

                // Nappal: 08:00 és 19:59 között
                if (óra >= 8 && óra < 20)
                {
                    nappalPercek++;
                }
                else
                {
                    éjszakaPercek++;
                }

                segéd = segéd.AddMinutes(1);
            }

            return (Math.Floor(nappalPercek), Math.Floor(éjszakaPercek));
        }
    }
}
