using PokemonApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonApp
{
    public class PokemonAgua : Pokemon, IHabilidadesTipoAgua
    {
        public PokemonAgua(string nombre, int ataque, int vida) : base(nombre, ataque, vida)
        {
        }

        public override void Atacar(Pokemon objetivo)
        {
            double ataque = Ataque;

            if (objetivo is PokemonFuego)
            {
                ataque *= 2;
            }
            if (objetivo is PokemonHierba)
            {
                ataque *= 10;
            }

            objetivo.Vida -= ataque;
            Console.WriteLine($"{Nombre} ha usado ataque normal en {objetivo.Nombre}\n");
        }

        public void Hidrobomba(Pokemon objetivo)
        {
            double ataque = Ataque * 2;
            objetivo.Vida -= ataque;
            Console.WriteLine($"{Nombre} ha usado hidrobomba en {objetivo.Nombre}\n");
        }
    }
}
