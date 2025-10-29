using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class Arqueiro : Personagem
    {
        public Arqueiro(string nome) : base(nome)
        {
            Nome = nome;
            Forca = (Nivel * 4) + 10;
        }
    }
}
