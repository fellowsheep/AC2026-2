# AC2026-2

Exemplos de aula da Atividade Acadêmica **Animação Computadorizada** (2026/2), do curso de graduação em **Jogos Digitais da Unisinos**.

São projetos curtos, feitos ao longo do semestre para ilustrar os tópicos vistos em aula. O código tem **foco didático**: prioriza a clareza do conceito em vez de robustez ou boas práticas de produção.

Todos os projetos usam **Godot 4.6** (renderizador *GL Compatibility*). Para abrir um deles, importe a pasta correspondente (a que contém o `project.godot`) no gerenciador de projetos da Godot.

---

## Projetos

| Projeto | Linguagem | Tópico |
| ------- | --------- | ------ |
| [`exemplo-interpolacao`](exemplo-interpolacao) | C# | Interpolação linear e curvas Catmull-Rom |
| [`exemplo-timeline-aula`](exemplo-timeline-aula) | GDScript | Animação por keyframes com `AnimationPlayer` |
| [`suzanne-shapekeys`](suzanne-shapekeys) | GDScript | Deformação de malha com *shape keys* / *blend shapes* |
| [`framework-som-animacao`](framework-som-animacao) | GDScript | Animação procedural guiada pelo espectro de áudio |
| [`controle-personagem`](controle-personagem) | GDScript | Controle de animações de personagem: `AnimationPlayer` × `AnimationTree` |

---

### `exemplo-interpolacao`

Um ratinho percorre uma trajetória até o queijo, passando por pontos de controle posicionados na cena. A curva é gerada por código a partir desses pontos, e a resolução (quantos pontos por segmento) é configurável.

- `Curve3D.cs`: classe base que coleta os pontos de controle e instancia os pontos da curva.
- `LinearCurve.cs`: interpolação linear (`Lerp`) entre pontos consecutivos.
- `CatmullRomCurve.cs`: spline Catmull-Rom na forma matricial (vetor **T** · matriz base · vetor geometria), duplicando o primeiro e o último ponto para a curva passar pelos extremos.
- `Rato.cs`: faz o personagem seguir os pontos da curva com velocidade constante e orientado na direção do movimento (`LookAt`).

> Requer a versão **.NET** da Godot.

### `exemplo-timeline-aula`

Introdução à animação por *keyframes* na timeline do `AnimationPlayer`.

- `main.gd`: toca a animação `cubo_move` da cena e dispara a rotação dos cubos ao pressionar Espaço/Enter.
- `cubo.gd`: cubo reutilizável que expõe um método `girar()` chamando sua própria animação.
- `cubo_player.gd`: um `CharacterBody3D` controlável pelas setas, que toca a animação de giro de trás para frente (`play_backwards`) ao pular.

### `suzanne-shapekeys`

A Suzanne (macaca do Blender), exportada em `.glb` com *shape keys*, que chegam à Godot como *blend shapes*. Uma animação feita no Blender toca ao iniciar, e o teclado ativa cada forma com uma transição suave via `Tween` (easing cúbico).

| Tecla | Efeito |
| ----- | ------ |
| `1`, `2`, `3` | Ativa *Key 1*, *Key 2* e *Key 3* |
| `4` | Ativa a deformação *SimpleDeform* |
| `0` | Volta para a malha base |

### `framework-som-animacao`

Framework base para um trabalho da disciplina: lê o espectro de áudio em tempo real (FFT via `AudioEffectSpectrumAnalyzer`), converte para decibéis e entrega a energia por faixa de frequência normalizada entre 0 e 1. O objetivo é que os alunos se concentrem em **mapear esses dados para animações** (movimentação de objetos, deformação de malhas ou expressões faciais/corporais).

O projeto tem um [README próprio](framework-som-animacao/README.md) com a configuração do *audio bus*, a fundamentação teórica (Nyquist, resolução por *bin*, escala em dB), a API e um exemplo de uso.

### `controle-personagem`

O mesmo personagem animado (astronauta) controlado de duas formas, para comparar as abordagens:

- **Com `AnimationPlayer`** (`Main.tscn`, `animation_controller.gd`): troca de animações direto no código, com a fila (`queue`) encadeando as três etapas do pulo.
- **Com `AnimationTree`** (`MainAnimationTree.tscn`, `animation_tree_controller.gd`): máquina de estados e transições com `playback.travel()`.

Nas duas versões o planeta gira sob os pés do personagem com velocidade que depende do estado atual (parado, caminhando, correndo ou pulando), lida pelo `planeta.gd` ou pelo `planeta_tree.gd`. Os comandos de caminhar, correr e pular usam as ações `caminhar`, `correr` e `pular` do *Input Map*.

Modelos: *Astronaut* e *Planet* por Quaternius, e *Hyper Casual Character* por J-Toastie (CC-BY), todos via [Poly Pizza](https://poly.pizza). Ver `Creditos.txt`.

---

## Outros arquivos

- [`misc/`](misc): modelos de README para os alunos usarem nos repositórios e projetos de entrega da disciplina.
