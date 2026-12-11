Console.WriteLine("=== BATALHA POR TURNOS ===");

Personagem heroi = new Personagem("Herói", 100, 14, 22);
Personagem monstro = new Personagem("Goblin", 30, 5, 9);

Console.WriteLine($"{heroi.Nome}: {heroi.Vida} PV");
Console.WriteLine($"{monstro.Nome}: {monstro.Vida} PV");
