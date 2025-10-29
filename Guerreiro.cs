using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class Guerreiro : Personagem
    {
        public Guerreiro(string nome) : base(nome) {
            Nome = nome;
            Forca = Forca * 2;
        }
    }
}
