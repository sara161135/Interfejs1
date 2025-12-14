using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfejs1
{
    internal class Korpa : IKupovina , IProdaja
    {
        private Artikal[] niz;
        private int brArtikala;

        public Korpa(int brArtikala)
        {
            this.brArtikala = brArtikala;
            niz = new Artikal[10];
        }

        public override string ToString()
        {
            string s = "";
            foreach (Artikal a in niz)
            {
                {
                    if (a != null)
                    {
                        s += a.ToString();
                    }
                }
            }

            return s;


        }

        void IKupovina.Dodaj(Artikal a)
        {
            if (brArtikala < niz.Length)
            {
                niz[brArtikala++] = a;

            }
        }

        float IProdaja.UkupnaCena()
        {
            float ukupnaCena = 0.0f;

            foreach (Artikal a in niz)
            {
                if (a != null)
                {
                    ukupnaCena += a.ProdajnaCena();
                }

            }

            return ukupnaCena;
        }
    }
}
