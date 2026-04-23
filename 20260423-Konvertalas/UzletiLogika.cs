using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260423_Konvertalas
{
    public class UzletiLogika
    {
        public static int NappaliÓradíj = 600;
        public static int EstiÓradíj = 300;
        private static int DíjSzámítás(ParkolasLog parkolas)
        {
            if (parkolas.ÜgyfélTípus == "VIP")
                return 2000;
            int végösszeg = parkolas.MegkezdettÓraNappal * NappaliÓradíj + parkolas.MegkezdettÓraÉjszaka * EstiÓradíj;
            if (parkolas.ÜgyfélTípus == "Uzleti" && végösszeg > 10_000)
                végösszeg = (int)Math.Ceiling(végösszeg * 0.9);
            return végösszeg;
        }
        public static List<ParkolasDij> Számolás(List<ParkolasLog> parkolások)
        {
            List<ParkolasDij> parkolásDíjak = new List<ParkolasDij>();
            foreach (ParkolasLog log in parkolások)
            {
                parkolásDíjak.Add(new ParkolasDij(log.Rendszám, DíjSzámítás(log)));
            }
            return parkolásDíjak;
        }
    }
}
