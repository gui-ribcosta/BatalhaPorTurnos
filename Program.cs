Console.WriteLine("=== BATALHA POR TURNOS ===");

Personagem heroi = new Personagem("Herói", 100, 14, 22);
Personagem monstro = new Personagem("Goblin", 30, 5, 9);
Random sorteador = new Random();
List<int> pocoes = new List<int> { 30, 30, 30 };

while (heroi.Vida > 0 && monstro.Vida > 0)
{
    Console.WriteLine($"\n{heroi.Nome}: {heroi.Vida}/{heroi.VidaMaxima} PV");
    Console.WriteLine($"{monstro.Nome}: {monstro.Vida}/{monstro.VidaMaxima} PV");
    Console.WriteLine($"Poções disponíveis: {pocoes.Count}");
    Console.Write("1 - Atacar | 2 - Usar poção: ");

    string? entrada = Console.ReadLine();
    if (entrada == null)
    {
        return;
    }

    switch (entrada)
    {
        case "1":
            Atacar(heroi, monstro, sorteador, 20);
            break;
        case "2":
            if (!UsarPocao(heroi, pocoes))
            {
                continue;
            }
            break;
        default:
            Console.WriteLine("Opção inválida. Escolha 1 ou 2.");
            continue;
    }

    if (monstro.Vida > 0)
    {
        Atacar(monstro, heroi, sorteador, 0);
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

static void Atacar(Personagem atacante, Personagem alvo, Random sorteador, int chanceCritico)
{
    int dano = sorteador.Next(atacante.DanoMinimo, atacante.DanoMaximo + 1);
    if (chanceCritico > 0 && sorteador.Next(1, 101) <= chanceCritico)
    {
        dano = dano * 2;
        Console.WriteLine("Ataque crítico! Dano dobrado.");
    }

    alvo.Vida = alvo.Vida - dano;
    if (alvo.Vida < 0)
    {
        alvo.Vida = 0;
    }

    Console.WriteLine($"{atacante.Nome} causou {dano} de dano. {alvo.Nome} ficou com {alvo.Vida} PV.");
}

static bool UsarPocao(Personagem heroi, List<int> pocoes)
{
    if (pocoes.Count == 0)
    {
        Console.WriteLine("Você não tem poções.");
        return false;
    }

    int vidaAnterior = heroi.Vida;
    heroi.Vida = heroi.Vida + pocoes[0];
    if (heroi.Vida > heroi.VidaMaxima)
    {
        heroi.Vida = heroi.VidaMaxima;
    }

    pocoes.RemoveAt(0);
    int cura = heroi.Vida - vidaAnterior;
    Console.WriteLine($"Poção usada. Você recuperou {cura} PV e ficou com {heroi.Vida} PV.");
    return true;
}
