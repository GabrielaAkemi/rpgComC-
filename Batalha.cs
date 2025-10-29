using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class Batalha
    {
        public int jogarOsDados()
        {
            Random rnd = new Random();
            return rnd.Next(1, 20);
        }

        public void start()
        {
            Console.WriteLine("Selecione o personagem desejado:");
            Console.WriteLine("1 - Guerreiro, O dano é dobrado. \n2 - Mago, O dano é triplicado, porém metade do seu dano é aplicado em você.\n3 - Arqueiro, O dano é seu nivel multiplicado por 4 + 10.");
            int opcao = Convert.ToInt32(Console.ReadLine());

            Personagem personagem1;
            if (opcao == 1)
            {
                Console.WriteLine($"Você escolheu o Guerreiro!!");
                 personagem1 = new Guerreiro("Você");
            }
            else if (opcao == 2)
            {
                Console.WriteLine($"Você escolheu o Mago!!");
                personagem1 = new Mago("Você");
            }
            else
            {
                Console.WriteLine($"Você escolheu o Arqueiro");
                personagem1 = new Arqueiro("Você");
            }

            int n = 1;
            while (n < 4) { 
                int inimigo = inimigoAleatorio();

                Personagem personagem2;
                if (inimigo == 1)
                {
                    Console.WriteLine("O inimigo escolheu Guerreiro");
                    personagem2 = new Guerreiro("Inimigo");
                }
                else if (inimigo == 2)
                {
                    Console.WriteLine("O inimigo escolheu Mago");
                    personagem2 = new Mago("Inimigo");
                }
                else
                {
                    Console.WriteLine("O inimigo escolheu Arqueiro");
                    personagem2 = new Arqueiro("Inimigo");
                }

                bool inimigoAtaca = false;
                while (personagem2.Vida > 0 && personagem1.Vida > 0)
                {
                    if (inimigoAtaca)
                    {
                        inimigoAtaca = false;
                        int valorDadosDefesa = jogarOsDados();
                        int valorDadosAtaque = jogarOsDados();

                        Console.WriteLine($"Valor do dado de ataque: {valorDadosAtaque}");
                        Console.WriteLine($"Valor do dado de defesa: {valorDadosDefesa}");


                        if (valorDadosDefesa > valorDadosAtaque)
                        {
                            personagem1.Defender(0);
                        }
                        else
                        {
                            double valorAtaque = personagem2.Atacar(valorDadosAtaque);
                            personagem1.Defender(valorAtaque);
                        }
                        Console.WriteLine("\n");
                    }
                    else
                    {
                        inimigoAtaca = true;
                        int valorDadosDefesa = jogarOsDados();
                        int valorDadosAtaque = jogarOsDados();

                        Console.WriteLine($"Valor do dado de ataque: {valorDadosAtaque}");
                        Console.WriteLine($"Valor do dado de defesa: {valorDadosDefesa}");


                        if (valorDadosDefesa > valorDadosAtaque)
                        {
                            personagem2.Defender(0);
                        }
                        else
                        {
                            double valorAtaque = personagem1.Atacar(valorDadosAtaque);
                            personagem2.Defender(valorAtaque);
                        }
                        Console.WriteLine("\n");
                    }
                }

                if (personagem1.Vida <= 0)
                {
                    Console.WriteLine($"{personagem1.Nome} Perdeu o {n}° round!!");
                    break;
                }
                else {
                    Console.WriteLine($"{personagem1.Nome} Ganhou o {n}° round!!");
                }

                Console.WriteLine("\n--------------------------------\n");

                n += 1;
            }
        }
        public int inimigoAleatorio()
        {
            Random rnd = new Random();
            return rnd.Next(1, 3);
        }
    }
}
