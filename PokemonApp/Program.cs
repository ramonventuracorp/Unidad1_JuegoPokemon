using PokemonApp;

PokemonAgua pokemonAgua = new PokemonAgua("Mudkip", 2, 200);
PokemonFuego pokemonFuego = new PokemonFuego("Charmander", 2, 300);
PokemonHierba pokemonHierba = new PokemonHierba("Trico", 2, 300);

// MOSTRAR INFORMACION INICIAL
Console.WriteLine("=======================MOSTRANDO INFORMACION INICIAL============");
pokemonAgua.MostrarInformacion();
pokemonFuego.MostrarInformacion();
pokemonHierba.MostrarInformacion();
Console.WriteLine("=================================================================");

// SIMULAR ATAQUES
//pokemonAgua.Atacar(pokemonFuego);
//pokemonAgua.Atacar(pokemonHierba);
//pokemonAgua.Hidrobomba(pokemonFuego);

//pokemonHierba.Curacion();

int contador = 0;
while (pokemonAgua.Vida >0 && pokemonFuego.Vida > 0)
{
    contador += 1;
    Console.WriteLine($"\n=======================TURNO {contador}======================");
    pokemonAgua.Atacar(pokemonFuego);
    pokemonFuego.Atacar(pokemonAgua);
}

Console.WriteLine("\nINFORMACION DESPUES DE BATALLA");
pokemonFuego.MostrarInformacion();
pokemonHierba.MostrarInformacion();
pokemonAgua.MostrarInformacion();

