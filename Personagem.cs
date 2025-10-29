using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class Personagem
    {
        public string Nome {  get; set; }
        public int Nivel { get; set; } = 1;
        public double Vida { get; protected set; } = 100;
        public int Forca { get; protected set; } = 5;
        public int Defesa {  get; protected set; } = 5;

        public Personagem(string nome) {
            Nome = nome;
        } 
        public virtual double Atacar(int valorDosDados)
        {
            double dano = Forca * valorDosDados;
            Console.WriteLine($"{Nome} causou {dano} de dano!!");
            return dano;
        }

        public virtual void Defender(double dano)
        {
            if (dano == 0)
            {
                Console.WriteLine($"{Nome} defendeu o ataque!!");
                return;
            }

            double danoFinal = Math.Max(dano - Defesa, 0);
            Vida -= danoFinal;

            if (Vida <= 0)
            {
                Console.WriteLine($"{Nome} Perdeu!");
            }
            else
            {
                Console.WriteLine($"{Nome} perdeu {danoFinal} de vida! Vida atual: {Vida}");

            }
        }
    }
}
