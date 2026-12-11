Console.WriteLine("=== BATALHA POR TURNOS ===");

Personagem heroi = new Personagem("Herói", 100, 14, 22);
Random sorteador = new Random();
List<int> pocoes = new List<int> { 30, 30, 30 };

int dificuldade;
do
{
    Console.WriteLine("1 - Fácil | 2 - Normal | 3 - Difícil");
    Console.Write("Dificuldade: ");
    string? entrada = Console.ReadLine();
    if (entrada == null)
    {
        Console.WriteLine("Sessão encerrada.");
        return;
    }

    if (int.TryParse(entrada, out dificuldade) && dificuldade >= 1 && dificuldade <= 3)
    {
        break;
    }

    Console.WriteLine("Dificuldade inválida. Escolha 1, 2 ou 3.");
} while (true);

int bonusVida = 0;
int bonusDano = 0;
string nomeDificuldade = "Normal";

switch (dificuldade)
{
    case 1:
        bonusVida = -8;
        bonusDano = -3;
        nomeDificuldade = "Fácil";
        break;
    case 3:
        bonusVida = 8;
        bonusDano = 3;
        nomeDificuldade = "Difícil";
        break;
}

List<Personagem> monstros = new List<Personagem>
{
    new Personagem("Goblin", 38 + bonusVida, 6 + bonusDano, 10 + bonusDano),
    new Personagem("Orc", 54 + bonusVida, 9 + bonusDano, 14 + bonusDano),
    new Personagem("Ogro", 70 + bonusVida, 12 + bonusDano, 17 + bonusDano)
};

Console.WriteLine($"Dificuldade escolhida: {nomeDificuldade}");

for (int indice = 0; indice < monstros.Count; indice++)
{
    Personagem monstro = monstros[indice];
    Console.WriteLine($"\n--- Batalha {indice + 1}/{monstros.Count} | {monstro.Nome} ---");

    while (heroi.Vida > 0 && monstro.Vida > 0)
    {
        Console.WriteLine($"\n{heroi.Nome}: {heroi.Vida}/{heroi.VidaMaxima} PV");
        Console.WriteLine($"{monstro.Nome}: {monstro.Vida}/{monstro.VidaMaxima} PV");
        Console.WriteLine($"Poções disponíveis: {pocoes.Count}");
        Console.Write("1 - Atacar | 2 - Usar poção: ");

        string? entrada = Console.ReadLine();
        if (entrada == null)
        {
            Console.WriteLine("Sessão encerrada.");
            return;
        }

        if (!int.TryParse(entrada, out int acao))
        {
            Console.WriteLine("Opção inválida. Escolha 1 ou 2.");
            continue;
        }

        switch (acao)
        {
            case 1:
                Atacar(heroi, monstro, sorteador, 20);
                break;
            case 2:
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

    if (heroi.Vida == 0)
    {
        break;
    }

    Console.WriteLine($"{monstro.Nome} foi derrotado!");
    if (indice + 1 < monstros.Count)
    {
        Console.WriteLine($"Próximo monstro: {monstros[indice + 1].Nome}.");
    }
}

if (heroi.Vida > 0)
{
    Console.WriteLine($"\nVitória! Você derrotou todos os monstros com {heroi.Vida} PV restantes.");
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

    if (heroi.Vida == heroi.VidaMaxima)
    {
        Console.WriteLine("Sua vida já está cheia. A poção foi guardada.");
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
