# Arena Multiplayer

Arena 2D top-down para 2 a 4 jogadores, com autoridade do host. Feita em Unity 6.3 e Photon Fusion 2.1.

Em desenvolvimento.

- `Assets/Arena/Match`: regras, fases e placar da partida em C# puro, sem depender da Unity
- `Assets/Arena/Room`: código da sala, também em C# puro
- `Assets/Arena/Movement`: cálculo do movimento e do empurrão, igual no host e no cliente
- `Assets/Arena/Network`: conexão, spawn, input, movimento, combate e partida (Fusion)
- `Assets/Arena/UI`: telas em UI Toolkit, sem conhecer a rede
- `Assets/Arena/Tests/EditMode`: testes das regras, do placar, do código da sala e do movimento

## Rodar

O Fusion não vai no repositório, então na primeira vez:

1. Abra a pasta no Unity Hub com a versão 6000.3.9f1. Até o passo 3, erros de compilação são esperados.
2. Baixe o [Fusion 2.1.4](https://doc.photonengine.com/fusion/current/getting-started/sdk-download) e importe o pacote.
3. Crie um app Fusion 2 em [photonengine.com](https://www.photonengine.com) e cole o App ID na janela do Fusion.
4. Em **Tools > Fusion > Network Project Config**, ative **Lag Compensation** e ponha **Hitbox Buffer Length In Ms** em 500. Sem isso, os tiros não funcionam.
5. Abra a cena `Assets/Arena/Scenes/Arena` e aperte Play.

Para testar com mais de um jogador na mesma máquina, use **Window > Multiplayer > Multiplayer Play Mode**.

## Testes

Na Unity: **Window > General > Test Runner > EditMode > Run All**.
