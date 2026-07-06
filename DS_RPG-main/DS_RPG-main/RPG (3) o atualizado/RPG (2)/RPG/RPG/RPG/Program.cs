
using RPG;
using System;
using System.Drawing;


Personagem A = new Arqueiro();
Personagem M = new Mago();
Personagem G = new Guerreiro();



Console.WriteLine("=================== ARQUEIRO ===================");
Console.WriteLine(new string('-', 50));
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("Nivel:" + " " + A.Nivel());
Console.WriteLine("Hp:" + " " + A.Vida());
Console.WriteLine(A.Atacar());
Console.WriteLine(A.Usarhabilidade());
Console.ResetColor();



Console.WriteLine("=================== MAGO ===================");
Console.WriteLine(new string('-', 50));
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("Nivel:" + " " + M.Nivel());
Console.WriteLine("Hp:" + " " + M.Vida());
Console.WriteLine(M.Atacar());
Console.WriteLine(M.Usarhabilidade());
Console.ResetColor();

Console.WriteLine("=================== GUERREIRO ===================");
Console.WriteLine(new string('-', 50));
Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("Nivel:" + " " + G.Nivel());
Console.WriteLine("Hp:" + " " + G.Vida());
Console.WriteLine(G.Atacar());
Console.WriteLine(G.Usarhabilidade());
Console.ResetColor();

Console.ReadKey();