using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonApp
{
    public abstract class Pokemon
    {
        private string nombre;
        private double ataque;
        private double vida;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public double Ataque
        {
            get { return ataque; }
            set { ataque = value; }
        }

        public double Vida 
        { 
            get { return vida; } 
            set { vida = value; } 
        }

        protected Pokemon(string nombre, int ataque, int vida)
        {
            this.nombre = nombre;
            this.ataque = ataque;
            this.vida = vida;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"\nINFORMACION\nNombre: {Nombre}\nAtaque: {Ataque}\nVida: {Vida}"); 
        }

        public abstract void Atacar(Pokemon objetivo);
    }
}
