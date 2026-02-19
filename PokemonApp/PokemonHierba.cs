using PokemonApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonApp
{
    internal class PokemonHierba : Pokemon, IHabilidadesTipoHierba
    {
        public PokemonHierba(string nombre, int ataque, int vida) : base(nombre, ataque, vida)
        {
        }

        public override void Atacar(Pokemon objetivo)
        {
            double ataque = Ataque;

            if (objetivo is PokemonAgua)
            {
                ataque *= 2;
            }

            objetivo.Vida -= ataque;
            Console.WriteLine($"{Nombre} ha usado ataque normal en {objetivo.Nombre}\n");
        }

        public void Curacion()
        {
            double puntosPorCurar = 10;
            Vida += puntosPorCurar;
            Console.WriteLine($"{Nombre} ha usado curacion. Se restablecerion {puntosPorCurar} puntos de salud\n");
        }
    }
}
