using RPG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class Arqueiro : Personagem
    {
        public override double Atacar()
        {
            Console.WriteLine($"ATAQUE:" + " " + "Longa distancia!");
            return 15;
        }

       

        public override double Usarhabilidade()
        {
            Console.WriteLine("HABILIDADE:" + " " + "Flecha celestial");

            return 100;
        }

        public override double Nivel()
        {
            return 100;
        }

        public override double Vida()
        {
            return 100;
        }
    }
}

