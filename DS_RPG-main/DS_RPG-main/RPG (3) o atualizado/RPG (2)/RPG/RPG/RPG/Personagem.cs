using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class Personagem
    {
        public string Nome { get; set; }
        public string Idade { get; set; }
        public string nivel { get; set; }
        public string hp { get; set; }


        public virtual double Atacar()
        {

            Console.WriteLine("ATAQUE");
            return 0;
        }

        public virtual double Vida()
        {
            return 100;
        }

        public virtual double Nivel()
        {
         
            return 100;
        }

        public virtual double Usarhabilidade()
        {

            Console.WriteLine("HABILIDADE");
            return 0;
        }

        

    }
}
