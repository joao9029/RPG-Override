using RPG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class  Mago : Personagem
    {
        

        public override double Atacar()
        {
            Console.WriteLine($"ATAQUE:" + " " + "Media distaçia!");
            return 20;
        }



        public override double  Usarhabilidade()
        {
            Console.WriteLine("HABILIDADE:" +" "+ "BLACK HOLE");
        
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

