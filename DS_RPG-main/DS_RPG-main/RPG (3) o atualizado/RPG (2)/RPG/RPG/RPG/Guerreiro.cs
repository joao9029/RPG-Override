using RPG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG   
{
    internal class Guerreiro : Personagem
    {
        public override double Atacar()
        {
            Console.WriteLine($"ATAQUE:" + " " + "Corpo a corpo!");
            return 30;
        }


        public override double Usarhabilidade()
        {
            Console.WriteLine("HABILIDADE:" + " " + "Excalibur");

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
