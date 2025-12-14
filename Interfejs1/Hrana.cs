using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfejs1
{
    internal class Hrana : Artikal
    {
        protected float preostaliRokUpotrebe;

        public Hrana(float preostaliRokUpotrebe, string naziv, int cena) : base(naziv, cena)
        {
            this.preostaliRokUpotrebe = preostaliRokUpotrebe;

        }

        public override float ProdajnaCena()
        {
            float cenna = cena;
            if (preostaliRokUpotrebe < 10)
            {
                cenna = cenna * 0.4f;
            }
            else
            {
                cenna = cena;
            }

            return cenna;

        }

        public override string ToString()
        {
            return base.ToString() + "Preostali rok upotrebe : " + preostaliRokUpotrebe + " \n";
        }
    }
}
