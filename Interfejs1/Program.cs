using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfejs1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            IKupovina k = new Korpa(2);
           
            Artikal a1 = new Pice(10,"Mleko", 100);
            Artikal a2 = new Hrana(10, "Hleb", 50);
            Artikal a3 = new Hrana(10, "Jaja", 200);

            k.Dodaj(a1);
            k.Dodaj(a2);
            k.Dodaj(a3);

            IProdaja p = (IProdaja)k;

            p.UkupnaCena();

            Console.WriteLine("Sadrzaj korpe je : \n");
            Console.WriteLine(k);

            Console.WriteLine("Ukupna cena je : " + p.UkupnaCena());
        }
    }
}
