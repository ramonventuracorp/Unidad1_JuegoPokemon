using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonApp.Interfaces
{
    public interface IHabilidadesTipoFuego
    {
        void HuirDeLaBatalla(Pokemon objetivo);
        void TorbellinoDeFuego(Pokemon objetivo);
        void BolaDeFuego(Pokemon objetivo);
    }
}
