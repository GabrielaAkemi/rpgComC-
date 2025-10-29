using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class Mago : Personagem
    {
        public Mago(string nome) : base(nome)
        { 
            Nome = nome;
            Forca = (Forca * 3);
        }

        override public double Atacar(int valorDosDados)
        {
            double dano = Forca * valorDosDados;
            double danoRecebido = Forca / 2;
            Vida -= danoRecebido;
            Console.WriteLine($"{Nome} perdeu {danoRecebido}");
            Console.WriteLine($"{Nome} causou {dano} de dano!!");
            return dano;
        }
    }
}
