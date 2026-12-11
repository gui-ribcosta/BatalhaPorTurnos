Console.WriteLine("=== BATALHA POR TURNOS ===");

Personagem heroi = new Personagem("Herói", 100, 14, 22);
Personagem monstro = new Personagem("Goblin", 30, 5, 9);
Random sorteador = new Random();

while (heroi.Vida > 0 && monstro.Vida > 0)
{
    Console.WriteLine($"\n{heroi.Nome}: {heroi.Vida}/{heroi.VidaMaxima} PV");
    Console.WriteLine($"{monstro.Nome}: {monstro.Vida}/{monstro.VidaMaxima} PV");
    Console.Write("1 - Atacar: ");

    string? entrada = Console.ReadLine();
    if (entrada == null)
    {
        return;
    }

    if (entrada != "1")
    {
        Console.WriteLine("Escolha 1 para atacar.");
        continue;
    }

    Atacar(heroi, monstro, sorteador);

    if (monstro.Vida > 0)
    {
        Atacar(monstro, heroi, sorteador);
    }
}

if (heroi.Vida > 0)
{
    Console.WriteLine($"Vitória! {monstro.Nome} foi derrotado.");
}
else
{
    Console.WriteLine("Derrota! O herói chegou a 0 PV.");
}

static void Atacar(Personagem atacante, Personagem alvo, Random sorteador)
{
    int dano = sorteador.Next(atacante.DanoMinimo, atacante.DanoMaximo + 1);
    alvo.Vida = alvo.Vida - dano;
    if (alvo.Vida < 0)
    {
        alvo.Vida = 0;
    }

    Console.WriteLine($"{atacante.Nome} causou {dano} de dano. {alvo.Nome} ficou com {alvo.Vida} PV.");
}
