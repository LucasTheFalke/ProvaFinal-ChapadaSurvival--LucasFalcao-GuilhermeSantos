# CHAPADA SURVIVAL — 2D Isometric Zombie Survival

[![Watch Now](https://img.shields.io/badge/Watch%20Now-Gameplay%20Trailer-e11d48?style=for-the-badge&logo=youtube&logoColor=white)](https://youtu.be/tND_ttwaUQU)
[![Play on Unity Play](https://img.shields.io/badge/Play%20on-Unity%20Play-0ea5e9?style=for-the-badge&logo=unity&logoColor=white)](https://play.unity.com/pt/games/710c18c2-3708-47a8-92d3-020fa539002a/chapada-survival)

> 🇧🇷 **Versão em Português abaixo / Portuguese version below**

---

## English Version

---

### High Concept

**Survive the Outbreak** is a 2D isometric survival action game developed in Unity where the player explores a rural outbreak zone, fends off infected hordes, scavenges for fuel canisters, and races against a lethal gas countdown to escape by car[cite: 1]. Blending tense resource management with responsive top-down/isometric movement and directional shooting, every second counts as danger closes in from both the horde and the ticking clock[cite: 1].

---

### Gameplay and Mechanics

* **Movement & Aiming:** Move through the map using the movement keys (`WASD` as shown in the field manual, and arrow keys supported in `PlayerController`) with diagonal release tolerance so aiming stays smooth in 8 directions[cite: 1].
* **Shooting & Combat:** Press `Space` to fire directional shots that check wall occlusion and hit infected targets, briefly halting movement during the shot window and triggering hit/blood feedback[cite: 1].
* **Health, Healing & Damage Feedback:** Monitor the HP bar in the top-left corner and pick up medical kits found along the ground to recover health[cite: 1]. Taking damage triggers invulnerability frames, sprite flashing, and a subtle red screen flash, while lethal damage transitions into the Game Over screen[cite: 1].
* **Lethal Gas Timer:** A 4-minute countdown (`4:00` down to `0:00`) tracks the time remaining before the lethal gas hits—if time runs out before escaping, the run ends in defeat.
* **Roof Visibility:** Moving under building roofs smoothly fades roof tilemaps so the player retains clear sightlines indoors.
* **Camera Follow:** A smooth camera system tracks the player with configurable damping and subtle look-ahead along movement direction.
* **Zombie Archetypes:**
  * **Banshee (Fast):** High movement speed, low damage, and low HP—punishes players who get surrounded or hesitate.
  * **Average (Standard):** Balanced movement speed, moderate damage, and medium HP—the core threat across the outbreak zone[cite: 1].
  * **Tank (Heavy):** Slow movement speed, heavy damage, and high HP—acts as a tough bruiser that demands positioning and sustained fire[cite: 1].
* **Game Flow & UI:** Includes Start screen, How to Play screen, in-game HUD, Game Over screen (displaying eliminated zombies), and Victory screen (displaying total escape time and eliminated zombies).

---

### Objective

1. **Search and Collect Fuel:** Explore the outbreak area and collect **5 fuel canisters** scattered across the map[cite: 1].
2. **Watch Your Health & Clock:** Manage HP with medkits, stay clear of lethal zombie attacks, and reach extraction before the lethal gas timer expires[cite: 1].
3. **Return to the Vehicle:** Once all 5 fuel canisters are collected, head back to the car and make contact to trigger victory and record your completion time[cite: 1].

---

### Platform

* **Engine:** Unity (2D / Isometric)
* **Target Platform:** WebGL / Browser via **Unity Play** (desktop keyboard controls)

---
---

## Versão em Português

---

### High Concept

**Survive the Outbreak** é um jogo de ação e sobrevivência isométrico 2D feito na Unity no qual o jogador enfrenta um surto em área rural, lida com hordas de zumbis, coleta galões de combustível e corre contra o tempo antes que um gás mortal tome conta da área para escapar de carro[cite: 1]. O jogo combina exploração, controle de recursos, tiro direcional e feedback visual imediato em uma disputa constante contra as ameaças do mapa e o relógio[cite: 1].

---

### Gameplay e Mecânicas

* **Movimentação e Direção:** Movimente-se pelo cenário (`WASD` indicado no manual, além do suporte a setas no `PlayerController`) com tolerância ao soltar teclas na diagonal para manter a direção estável em 8 direções[cite: 1].
* **Disparo e Combate:** Pressione `Espaço` para atirar na direção atual, respeitando obstáculos/paredes e atingindo zumbis com feedback visual de impacto, recuo/atordoamento e contabilização de abates ao eliminar inimigos[cite: 1].
* **Vida, Kits de Cura e Feedback de Dano:** Acompanhe o medidor de HP no canto superior esquerdo e colete kits médicos encontrados no chão para recuperar vida[cite: 1]. Ao sofrer dano, o jogador conta com janela de invulnerabilidade, piscar no sprite e flash vermelho sutil na tela; se a vida zera, o jogo transita para a tela de Game Over[cite: 1].
* **Timer do Gás Mortal:** Um cronômetro regressivo de 4 minutos (`4:00` até `0:00`) marca o tempo até o gás mortal—se o tempo acabar antes da fuga, ocorre derrota.
* **Visibilidade sob Telhados:** Ao entrar sob telhados de construções, o script de visibilidade reduz suavemente a transparência do telhado para manter o campo de visão do jogador.
* **Câmera Suave:** Câmera com seguimento suavizado e avanço sutil (`look-ahead`) na direção do movimento do jogador.
* **Classes de Zumbis:**
  * **Banshee (Rápido):** Alta velocidade de deslocamento, pouco dano e baixo HP—pressiona rápido e exige mobilidade[cite: 1].
  * **Average (Padrão):** Velocidade moderada, dano médio e HP intermediário—a ameaça padrão espalhada pelo cenário[cite: 1].
  * **Tank (Pesado):** Movimento lento, dano alto e muito HP—exige espaço, precisão e atenção para não ser encurralado[cite: 1].
* **Fluxo de Telas e UI:** Conta com Menu Inicial, Como Jogar, HUD em partida, tela de Game Over (com contagem de zumbis abatidos) e tela de Vitória (exibindo o tempo total até a condição de vitória e os zumbis abatidos).

---

### Objetivo

1. **Coletar os 5 Canisters:** Vasculhe o mapa para coletar **5 galões de combustível**[cite: 1].
2. **Sobreviver ao Surto e ao Relógio:** Mantenha o HP sob controle com kits de cura, desvie ou elimine os zumbis e cumpra o objetivo antes que o timer do gás mortal zere[cite: 1].
3. **Voltar ao Carro:** Com os 5 canisters coletados, retorne até o automóvel e encoste nele para ativar a vitória e registrar seu tempo final[cite: 1].

---

### Plataforma

* **Motor:** Unity Ver 6.000.6.2f1 (2D / Isométrico)
* **Plataforma:** Web / Navegador via **Unity Play** (controles no teclado)
