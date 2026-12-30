# Tank It!

![Capa do Tank It!: um tanque azul e um laranja frente a frente](Docs/cover.png)

Arena de tanques 2D, vista de cima, para 2 a 4 jogadores, com autoridade do host. Feita em Unity 6.3 e Photon Fusion 2.1.

Cada partida dura 2 minutos ou até alguém fazer 10 pontos. Quem cai pode voltar em até 60 segundos com os mesmos pontos.

## Baixar e jogar

[Baixe a versão para Windows](https://github.com/thegreatgarzet/tank-it/releases/latest), extraia o `.zip` e abra `Tank It!.exe`. Um jogador cria a sala e passa o código aos outros. São precisos 2 jogadores: para testar sozinho, abra o jogo duas vezes.

## Telas

![Combate com três jogadores, visto pelo Jogador 2](Docs/screenshots/01-combate.png)

| Aquecimento | Acerto | Fim da partida |
|---|---|---|
| ![Sala com três jogadores esperando o host](Docs/screenshots/04-aquecimento.png) | ![Tiro acertando outro tanque](Docs/screenshots/02-tiro-certeiro.png) | ![Aviso de quem venceu](Docs/screenshots/05-fim-de-partida.png) |

## Controles

| Ação | Tecla |
|---|---|
| Andar | WASD ou setas |
| Mirar | Mouse |
| Atirar | Botão esquerdo do mouse |

O tanque vira para onde o jogador anda, e o canhão gira separado, para onde ele mira.

## Como a rede funciona

- **O host decide.** O cliente envia só a direção, a mira e o botão de tiro. Posição, dano e pontos são calculados no host.
- **O próprio personagem responde na hora.** O cliente prevê o movimento e o traço do tiro. Quando o estado do host chega, o Fusion corrige e refaz os ticks seguintes.
- **O tiro vale onde quem atirou via o alvo.** O host volta os alvos no tempo (lag compensation), com limite de 500 ms.
- **Todos veem a mira de todos.** A direção do canhão e a do corpo são estado de rede. O canhão é interpolado entre os ticks, para girar sem trancos.
- **Mortes no mesmo tick são justas.** Os acertos são juntados e resolvidos no fim do tick, então a ordem dos jogadores não muda o resultado.
- **Placar e relógio são estado, o aviso de morte é RPC.** Quem entra no meio da partida recebe o placar atual, sem os avisos antigos.
- **A reconexão usa um token secreto**, porque o id do jogador muda a cada entrada.

## Medições

Feitas no Editor, com 3 jogadores no mesmo computador. As de rede, com 150 ms de atraso simulado.

| | Antes | Depois |
|---|---|---|
| Resposta do próprio personagem (sem e com predição) | 250 ms | 28 ms |
| Tiros certos em alvo andando (histórico de 200 e de 500 ms) | 22 de 29 | 29 de 29 |
| Memória criada pelo placar, por quadro | 1.604 B | 8 B |
| Tempo do placar, por quadro | 0,064 ms | 0,012 ms |

## Limites conhecidos

- Se o host sai, a partida acaba: não há troca de host.
- O token vale até o jogo fechar. Quem fecha e abre de novo entra como jogador novo.
- Mira só com mouse. Controle por toque é o próximo passo.

## Organização

- `Assets/Arena/Match`: regras, fases e placar da partida em C# puro, sem depender da Unity
- `Assets/Arena/Room`: código da sala, também em C# puro
- `Assets/Arena/Movement`: cálculo do movimento e do empurrão, igual no host e no cliente
- `Assets/Arena/Network`: conexão, spawn, input, movimento, combate, visual do tanque e partida (Fusion)
- `Assets/Arena/UI`: telas em UI Toolkit, sem conhecer a rede
- `Assets/Arena/Tests/EditMode`: testes das regras, do placar, da reconexão, do código da sala e do movimento

## Rodar

O Fusion não vai no repositório, então na primeira vez:

1. Abra a pasta no Unity Hub com a versão 6000.3.9f1. Até o passo 3, erros de compilação são esperados.
2. Baixe o [Fusion 2.1.4](https://doc.photonengine.com/fusion/current/getting-started/sdk-download) e importe o pacote.
3. Crie um app Fusion 2 em [photonengine.com](https://www.photonengine.com) e cole o App ID na janela do Fusion.
4. Em **Tools > Fusion > Network Project Config**, ative **Lag Compensation** e ponha **Hitbox Buffer Length In Ms** em 500. Sem isso, os tiros não funcionam.
5. Abra a cena `Assets/Arena/Scenes/Arena` e aperte Play.

Para testar com mais de um jogador na mesma máquina, use **Window > Multiplayer > Multiplayer Play Mode**, ou gere um build em **File > Build Profiles** e jogue com ele e o Editor.

O build para Windows usa Direct3D 11. Com o Direct3D 12, a janela parou de responder no computador em que testei.

## Testes

Na Unity: **Window > General > Test Runner > EditMode > Run All**.
