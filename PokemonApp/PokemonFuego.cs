using PokemonApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonApp
{
    public class PokemonFuego : Pokemon, IHabilidadesTipoFuego
    {
        public PokemonFuego(string nombre, int ataque, int vida) : base(nombre, ataque, vida)
        {
        }

        public override void Atacar(Pokemon objetivo)
        {
            double ataque = Ataque;

            if (objetivo is PokemonHierba)
            {
                ataque *= 2;
            }

            objetivo.Vida -= ataque;
            Console.WriteLine($"{Nombre} ha usado ataque normal en {objetivo.Nombre}\n");
        }

        public void BolaDeFuego(Pokemon objetivo)
        {
            double ataque = Ataque * 3;

            objetivo.Vida -= ataque;
            Console.WriteLine($"{Nombre} ha usado bola de fuego en {objetivo.Nombre}\n");
        }

        public void HuirDeLaBatalla(Pokemon objetivo)
        {
            Console.WriteLine($"{Nombre} ha huido de la batalla.");
        }

        public void TorbellinoDeFuego(Pokemon objetivo)
        {
            double ataque = Ataque * 5;
            objetivo.Vida -= ataque;
            Console.WriteLine($"{Nombre} ha usado torbellino de fuego en {objetivo.Nombre}\n");
        }
    }
}
