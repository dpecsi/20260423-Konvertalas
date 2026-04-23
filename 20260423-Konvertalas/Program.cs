namespace _20260423_Konvertalas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<ParkolasLog> parkolások = ParkolasLog.LoadFromTxt("Parkolas.txt").ToList();
            List<ParkolasDij> díjak = UzletiLogika.Számolás(parkolások);
            //foreach (var parkolas in parkolasLogs)
            //{
            //    Console.WriteLine(parkolas);
            //}
            ParkolasDij.SaveToCsv("díjak.csv", díjak);
        }
    }
}
