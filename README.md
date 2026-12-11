# Batalha por Turnos

Jogo de console em C# desenvolvido para o Desafio 2 da mentoria Primeiros Commits. O objetivo é derrotar Goblin, Orc e Ogro em sequência antes que a vida do herói chegue a zero.

## Funcionalidades

- Herói e monstros são objetos da classe `Personagem` e cada um tem seus pontos de vida.
- A cada turno, você pode atacar com dano aleatório ou usar uma poção.
- As poções ficam em uma lista. Cada uso válido remove uma poção.
- O monstro contra-ataca após uma ação válida se ainda estiver vivo.
- Cada confronto termina quando um dos personagens chega a zero PV.
- O ataque e a cura ficam nos métodos `Atacar` e `UsarPocao`.

## Extras

- O herói tem 20% de chance de dobrar o dano de um ataque.
- Há três monstros consecutivos. Vida e poções são mantidas entre os confrontos.
- Os níveis Fácil, Normal e Difícil ajustam a vida e a faixa de dano dos inimigos.

## Tecnologias e execução

Use o SDK do .NET 8, o terminal e, opcionalmente, o VS Code. O projeto usa C# e a biblioteca padrão do .NET.

Abra a pasta que contém `BatalhaPorTurnos.csproj` no VS Code. No terminal integrado, execute:

```sh
dotnet --list-sdks
dotnet build
dotnet run
```

## Regras do jogo

1. Escolha `1` para Fácil, `2` para Normal ou `3` para Difícil.
2. O herói começa com 100 PV, dano base de 14–22 e três poções de até 30 PV.
3. Durante o turno, digite `1` para atacar ou `2` para usar uma poção.
4. Opção inválida, estoque vazio ou vida cheia deixam o jogador escolher novamente. Uma cura bem-sucedida gasta uma poção e dá direito ao contra-ataque.
5. Um golpe fatal encerra o confronto. Se o herói derrotar o Ogro, vence. Se ele perder toda a vida em qualquer luta, a partida acaba.

| Inimigo | Vida no Normal | Dano no Normal |
| --- | ---: | ---: |
| Goblin | 38 | 6–10 |
| Orc | 54 | 9–14 |
| Ogro | 70 | 12–17 |

No Fácil, cada inimigo recebe −8 PV e −3 em cada limite de dano. No Difícil, recebe +8 PV e +3 em cada limite.

## Autores

- Guilherme Ribeiro Costa Menezes
- **[Preencher com o nome completo da outra pessoa da dupla]**
