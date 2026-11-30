
# CHAPADA SURVIVAL — 2D Isometric Zombie Survival

<img width="1408" height="768" alt="WhatsApp Image 2026-11-28 at 18 50 01 (1)" src="https://github.com/user-attachments/assets/5a6786af-41f3-42a6-b415-fe6ad4c06862" />

[![Watch Now](https://img.shields.io/badge/Watch%20Now-Gameplay%20Trailer-e11d48?style=for-the-badge&logo=youtube&logoColor=white)](https://youtu.be/tND_ttwaUQU)
[![Play on Unity Play](https://img.shields.io/badge/Play%20on-Unity%20Play-0ea5e9?style=for-the-badge&logo=unity&logoColor=white)](https://play.unity.com/pt/games/710c18c2-3708-47a8-92d3-020fa539002a/chapada-survival)

> 🇧🇷 **Versão em Português abaixo / Portuguese version below**

---

## English Version

### Watch Now & Play on Unity Play

[![Watch Now](https://img.shields.io/badge/Watch%20Now-Gameplay%20Trailer-e11d48?style=for-the-badge&logo=youtube&logoColor=white)](https://youtu.be/tND_ttwaUQU)
[![Play on Unity Play](https://img.shields.io/badge/Play%20on-Unity%20Play-0ea5e9?style=for-the-badge&logo=unity&logoColor=white)](https://play.unity.com/pt/games/710c18c2-3708-47a8-92d3-020fa539002a/chapada-survival)

<img width="1457" height="861" alt="Captura de tela 2026-11-30 122101" src="https://github.com/user-attachments/assets/d9254aea-64ac-4f01-a61c-01322bf3bd65" />

---

### High Concept

**Survive the Outbreak** is a tense 2D isometric survival action game built in Unity where a lone survivor is trapped inside a quarantined rural town in the Chapada Diamantina, Bahia compound overrun by the infected. With a lethal chemical gas rapidly closing in on the perimeter, the player has only four minutes to venture out from their stalled escape vehicle, scavenge five scattered fuel canisters, manage scarce medical supplies, and fight through distinct zombie archetypes before making a final dash back to the car. You need to get back to Lençóis as soon as possible!

Designed around immediate, arcade-sharp responsiveness combined with survival-horror pressure, the game challenges players to balance risk and route planning on every run. Stepping into dilapidated houses dynamically reveals interiors beneath rooftops, every shot requires deliberate positioning and timing, and every encounter forces a tactical choice between conserving health, clearing threats, or sprinting toward the next fuel canister before the clock hits zero.

---

## InGame Lore

**Captain Silva** was dispatched on an urgent humanitarian supply run bound for Lençóis, carrying vital medical supplies and food rations packed inside his silver sedan as the outbreak spiraled out of control. Every mile through the rural roads meant racing against collapsing checkpoints, dwindling radio contact, and the spread of infection.

His convoy never made it to Lençóis. Entering Alvalavra, Silva’s silver sedan ran completely out of fuel, stranding him in a hostile rural perimeter just as a lethal gas began closing in on the area. Now stranded on foot with infected hordes roaming the roads and houses, Captain Silva has to scavenge five fuel canisters scattered across the map, keep his health intact with whatever medical kits he finds along the ground, and make it back to the vehicle before the four-minute gas countdown runs out.

<img width="1600" height="900" alt="WhatsApp Image 2026-11-30 at 12 17 31" src="https://github.com/user-attachments/assets/586fd48e-31ea-4866-9195-b0c76e758213" />

---

### Gameplay and Mechanics

* **Movement & Aiming:** Move across the map using `WASD` (as shown in the field manual) or the arrow keys, featuring diagonal release tolerance so 8-directional movement and aiming remain smooth and accurate[cite: 1].
* **Shooting & Combat:** Press `Space` to fire directional shots that respect wall occlusion, briefly anchor the player during the shot window, knock back and stun infected targets, and increment the elimination counter upon kills[cite: 1].
* **Health, Healing & Damage Feedback:** Monitor the HP bar in the top-left corner and collect medical kits found along the ground to restore health[cite: 1]. Taking damage triggers invulnerability frames, sprite flashing, and a subtle red screen vignette flash, while reaching zero HP triggers the death state and transitions to the Game Over screen[cite: 1].
* **Lethal Gas Timer:** A 4-minute countdown (`4:00` down to `0:00`) tracks the time remaining before the lethal gas blankets the area—if the timer reaches zero before extraction, the player succumbs to the gas and the run ends in defeat.
* **Roof Visibility:** Entering buildings smoothly fades roof tilemaps (`Roof` and `RoofDetails`) so the player maintains clear indoor visibility without losing environmental depth.
* **Camera Follow:** A smooth camera controller tracks the player with configurable damping and subtle look-ahead in the direction of movement.
* **Zombie Archetypes:**
  * **Banshee (Fast):** High movement speed, low damage, and low HP—punishes hesitation and quickly closes distance[cite: 1].
  * **Average (Standard):** Balanced movement speed, moderate damage, and medium HP—the core threat roaming the outbreak zone[cite: 1].
  * **Tank (Heavy):** Slow movement speed, heavy damage, and high HP—a durable bruiser that demands spacing and sustained fire[cite: 1].
* **Game Flow & UI:** Full loop featuring Start Menu, How to Play manual overlay, live in-game HUD, Game Over screen (displaying total zombies eliminated), and Victory screen (displaying total escape time and zombies eliminated).

 <img width="621" height="402" alt="WhatsApp_Image_2026-11-29_at_16 25 26-removebg-preview" src="https://github.com/user-attachments/assets/ce3a8a26-9ec7-43d5-8c07-446f5821119d" />

---

### Objective

1. **Search and Collect Fuel:** Explore the quarantined rural zone and collect **5 fuel canisters** scattered across the map[cite: 1].
2. **Watch Your Health & Clock:** Recover HP with ground medkits, survive encounters with different zombie classes, and complete your run before the 4-minute lethal gas countdown expires[cite: 1].
3. **Return to the Vehicle:** Once all 5 fuel canisters are secured, return to the getaway car and make contact to trigger victory and record your final escape time[cite: 1].

<img width="1600" height="900" alt="WhatsApp Image 2026-11-29 at 16 13 14" src="https://github.com/user-attachments/assets/87860541-aaf5-4770-ae92-b52c2a82f1ca" />

---

### Controls & Architecture Overview

| Key / Input | Action |
| :--- | :--- |
| `W A S D` / `Arrow Keys` | 8-directional movement & aiming[cite: 1] |
| `Space` | Fire weapon in facing direction[cite: 1] |

* **`PlayerController.cs`:** Handles 8-directional movement with diagonal tolerance, directional raycast/circlecast shooting, HP/medkit healing, damage feedback, gas death state, and victory freeze.
* **`ZumbiController.cs`:** Manages detection range, pursuit, attack cooldowns, hit stun/knockback, death physics cleanup, and score reporting.
* **`CanisterColetavel.cs` & `CarroVitoria.cs`:** Linked collection and extraction system requiring 5 canisters before touching the car triggers victory.
* **`MenuInicialUI.cs`:** Centralizes game states (`Time.timeScale`), menus, the 4-minute lethal gas countdown, escape timer, canister counter, and zombie elimination score.
* **`RoofVisibility.cs` & `SmoothCameraFollow.cs`:** Handles smooth rooftop transparency indoors and damped camera tracking.

---

### Platform

* **Engine:** Unity ver 6.000.6.2f1 (2D / Isometric)
* **Target Platform:** WebGL / Browser via **Unity Play** (desktop keyboard controls)
* **Device:** PC Windows/MacOS

---

### Development Transparency & AI Usage

This project was developed with human game design, art integration, level assembly, testing, and code adjustments assisted by generative AI tools for scripting iteration, debugging, and documentation:

* **Gemini** — *Google*
* **ChatGPT** — *OpenAI*
* **Claude** — *Anthropic*

> **Known Issues / Current Version Disclaimer:**
> Please note that this build still contains a few notable bugs. Spamming shots against heavy zombies (Tanks) may cancel their hitbox and freeze the enemy in place. Additionally, several map tiles use a simple sorting-order setup, so occasional noclips and tiles lacking collision physics are common in this version. The sound effects are also absent due to the copyright policies in the UnityPlay platform. The AI of main zombies is also contain simple AI setup, which may cause zombies to get stuck between walls or ignore phisical obstacles.

---

### Assets Credits

This project features 2D isometric environment tilesets, character sprites, and visual effects from the "Zombie Rural - HD Isometric Tileset" pack, created and illustrated by SmallScale Interactive.
All visual assets from this collection are used legally in accordance with the Standard Unity Asset Store End User License Agreement (EULA). Copyright and all intellectual property rights regarding these original art assets remain the exclusive property of SmallScale Interactive. All rights reserved.

---
---

## Versão em Português

### Assista Agora & Jogue no Unity Play

[![Assista Agora](https://img.shields.io/badge/Assista%20Agora-Gameplay%20Trailer-e11d48?style=for-the-badge&logo=youtube&logoColor=white)](https://youtu.be/tND_ttwaUQU)
[![Jogar no Unity Play](https://img.shields.io/badge/Jogar%20no-Unity%20Play-0ea5e9?style=for-the-badge&logo=unity&logoColor=white)](https://play.unity.com/pt/games/710c18c2-3708-47a8-92d3-020fa539002a/chapada-survival)

<img width="1457" height="861" alt="Captura de tela 2026-11-30 122101" src="https://github.com/user-attachments/assets/d9254aea-64ac-4f01-a61c-01322bf3bd65" />

---

### High Concept

**Survive the Outbreak** é um jogo tenso de ação e sobrevivência isométrico 2D desenvolvido na Unity, no qual um sobrevivente fica preso em uma zona rural em quarentena tomada por infectados. Com uma nuvem de gás mortal avançando rapidamente sobre o perímetro, o jogador tem apenas quatro minutos para sair de perto do seu carro sem combustível, vasculhar o cenário em busca de cinco galões espalhados pelo mapa, gerenciar kits médicos escassos e enfrentar diferentes classes de zumbis antes de correr de volta ao veículo para escapar. Você precisa voltar para Lençóis o mais rápido possível!

Projetado em torno de controles diretos e responsivos aliados à pressão constante do gênero survival, o jogo exige equilíbrio entre risco, combate e escolha de rota a cada partida. Entrar em casas abandonadas revela suavemente o interior sob os telhados, cada disparo exige posicionamento preciso e cada encontro força uma decisão tática entre economizar vida, eliminar ameaças ou avançar rumo ao próximo galão antes que o cronômetro zere.

---

### Narrativa 

O **Capitão Silva** partiu em uma missão urgente de transporte de suprimentos médicos e alimentos com destino a Lençóis, levando a carga no porta-malas e no interior de seu sedã prata enquanto o surto se espalhava sem controle. Cada trecho pelas estradas rurais exigia atenção redobrada diante do avanço da infecção e do isolamento das rotas.

Ele não chegou a completar a viagem até Lençóis. Ao alcançar a cidade de Alvalavra, o combustível do sedã prata acabou de vez, deixando-o preso em uma área rural tomada por zumbis justo quando um gás mortal passa a ameaçar o perímetro. Agora forçado a agir a pé entre casas e trilhas perigosas, o Capitão Silva precisa localizar cinco galões de combustível pelo cenário, usar kits de cura encontrados no chão para se manter vivo e retornar ao carro antes que o cronômetro de quatro minutos do gás mortal zere.

<img width="1600" height="900" alt="WhatsApp Image 2026-11-30 at 12 17 31" src="https://github.com/user-attachments/assets/586fd48e-31ea-4866-9195-b0c76e758213" />

---

### Gameplay e Mecânicas

* **Movimentação e Direção:** Movimente-se pelo cenário utilizando `WASD` (conforme o manual do jogo) ou as setas do teclado, contando com tolerância ao soltar teclas na diagonal para manter a mira e o deslocamento firmes em 8 direções[cite: 1].
* **Disparo e Combate:** Pressione `Espaço` para atirar na direção atual, respeitando paredes/obstáculos, travando brevemente o passo durante o disparo, aplicando recuo/atordoamento nos zumbis atingidos e contabilizando abates ao eliminá-los[cite: 1].
* **Vida, Kits de Cura e Feedback de Dano:** Acompanhe o quadrado/barra de HP no canto superior esquerdo e colete kits de cura espalhados pelo chão para recuperar vida[cite: 1]. Ao sofrer dano, o personagem recebe janela de invulnerabilidade, piscar no sprite e flash vermelho sutil na tela; ao zerar o HP, ocorre a animação de morte e a abertura da tela de Game Over[cite: 1].
* **Timer do Gás Mortal:** Um cronômetro regressivo de 4 minutos (`4:00` até `0:00`) marca o tempo restante antes que o gás mortal tome a região—se o tempo acabar antes da fuga, o jogador é abatido pelo gás e a partida termina em derrota.
* **Visibilidade sob Telhados:** Ao entrar sob telhados de construções, o sistema de visibilidade reduz suavemente a opacidade dos tilemaps de telhado (`Roof` e `RoofDetails`), mantendo a leitura clara do ambiente interno.
* **Câmera Suave:** Sistema de câmera com seguimento suavizado e avanço sutil (`look-ahead`) na direção em que o jogador se movimenta.
* **Classes de Zumbis:**
  * **Banshee (Rápido):** Alta velocidade de movimento, pouco dano e baixo HP—pune qualquer hesitação e encurta distância rapidamente[cite: 1].
  * **Average (Padrão):** Velocidade moderada, dano médio e HP intermediário—a ameaça padrão espalhada pela zona do surto[cite: 1].
  * **Tank (Pesado):** Movimento lento, dano alto e muito HP—um inimigo resistente que exige espaço, precisão e disparos contínuos[cite: 1].
* **Fluxo de Telas e UI:** Ciclo completo com Menu Inicial, tela de Como Jogar (manual), HUD ativo durante a partida, tela de Game Over (exibindo total de zumbis eliminados) e tela de Vitória (exibindo o tempo total de fuga e o total de zumbis eliminados).

 <img width="621" height="402" alt="WhatsApp_Image_2026-11-29_at_16 25 26-removebg-preview" src="https://github.com/user-attachments/assets/ce3a8a26-9ec7-43d5-8c07-446f5821119d" />


---

### Objetivo

1. **Coletar os 5 Canisters:** Explore a área rural em quarentena e colete os **5 galões de combustível** espalhados pelo mapa[cite: 1].
2. **Gerenciar Vida e Tempo:** Recupere HP com os kits de cura encontrados no chão, sobreviva aos encontros com as classes de zumbis e conclua a coleta antes que o cronômetro de 4 minutos do gás mortal zere[cite: 1].
3. **Voltar ao Automóvel:** Com os 5 canisters coletados, retorne até o carro e encoste nele para ativar a vitória e registrar seu tempo final[cite: 1].

<img width="1600" height="900" alt="WhatsApp Image 2026-11-29 at 16 13 14" src="https://github.com/user-attachments/assets/87860541-aaf5-4770-ae92-b52c2a82f1ca" />

---

### Controles e Visão Geral da Arquitetura

| Tecla / Comando | Ação |
| :--- | :--- |
| `W A S D` / `Setas` | Movimentação e mira em 8 direções[cite: 1] |
| `Espaço` | Disparar na direção em que o personagem está virado[cite: 1] |

* **`PlayerController.cs`:** Controla movimentação em 8 direções com tolerância diagonal, disparo direcional com verificação de parede, vida/cura por medkits, feedbacks visuais de dano, morte pelo gás e congelamento na vitória.
* **`ZumbiController.cs`:** Gerencia alcance de detecção, perseguição, intervalo de ataque, atordoamento/recuo ao levar tiro, desativação de física/colisão ao morrer e registro de abates.
* **`CanisterColetavel.cs` e `CarroVitoria.cs`:** Sistema interligado de coleta e extração que exige os 5 canisters antes de liberar a vitória ao encostar no carro.
* **`MenuInicialUI.cs`:** Centraliza estados do jogo (`Time.timeScale`), menus, timer regressivo de 4 minutos do gás mortal, cronômetro da partida, contador de canisters e placar de zumbis eliminados.
* **`RoofVisibility.cs` e `SmoothCameraFollow.cs`:** Gerenciam a transparência suave dos telhados em áreas internas e o acompanhamento suavizado da câmera.

---

### Plataforma

* **Motor:** Unity ver 6.000.6.2f1 (2D / Isométrico)
* **Plataforma:** Web / Navegador via **Unity Play** (controles no teclado)
* **Dispositivo:** PC - Windows/MacOS

---

### Transparência de Desenvolvimento e Uso de IA

Este projeto foi desenvolvido com game design, integração de assets, montagem de cenário, testes e ajustes de código realizados pelo desenvolvedor, com apoio de ferramentas de inteligência artificial generativa para iteração de scripts, depuração e documentação:

* **Gemini** — *Google*
* **ChatGPT** — *OpenAI*
* **Claude** — *Anthropic*

> **Problemas Conhecidos / Aviso da Versão Atual:**
> Vale ressaltar que esta versão ainda conta com alguns bugs relevantes. Disparar repetidamente (*spam* de tiros) contra zumbis pesados (Tanks) pode anular a hitbox e travar o inimigo no lugar. Além disso, muitos tiles do mapa utilizam uma configuração simples de ordem de exibição (*sorting order*), tornando comuns ocorrências de *noclip* e tiles sem física de colisão nesta versão. Efeitos Sonoros também se ausentam da versão, em decorrência de políticas referentes ao copyright na plataforma UnityPlay. Os zumbis também contam com um sistema de IA simplificado, o que pode ocasionar em NPCs ignorando barreiras e obstáculos, sem possuir "noção" de desvio e, muitas vezes, se encontrando presos em paredes físicas.

---

### Créditos referentes à assets

Este projeto utiliza tilesets isométricos 2D de cenário, sprites de personagens e efeitos visuais provenientes do pacote "Zombie Rural - HD Isometric Tileset", criado e ilustrado por SmallScale Interactive.
Todos os recursos visuais desta coleção são utilizados legalmente em conformidade com o Contrato de Licença de Usuário Final Padrão da Unity Asset Store (EULA). Os direitos autorais e toda a propriedade intelectual referentes a estas artes originais permanecem como propriedade exclusiva de SmallScale Interactive. Todos os direitos reservados.

