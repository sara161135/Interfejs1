using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfejs1
{
    abstract class Artikal
    {
        protected string naziv;
        protected int cena;

        public Artikal(string naziv, int cena)
        {
            this.naziv = naziv;
            this.cena = cena;
        }

        public virtual float ProdajnaCena()
        {
            return (float)cena;
        }


        public override string ToString()
        {
            return "Naziv :" + naziv + ", Cena : " + cena + ",";
        }
    }
}
