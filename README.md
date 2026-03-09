# Simulador de Assistência Técnica VR - iPhone 12

Este projeto é uma experiência interativa em Realidade Virtual desenvolvida para a **Atividade final Metaverso (Web 3.0)**. O simulador permite que o usuário explore a arquitetura interna de um smartphone e aprenda como é e como funciona.

## 📱 Sobre o Projeto
O objetivo é oferecer uma ferramenta de aprendizado onde o usuário pode "explodir" o dispositivo para visualizar suas partes internas. Ao interagir com componentes específicos, um sistema de HUD apresenta informações técnicas detalhadas, simulando uma bancada de manutenção.

### Funcionalidades Principais:
* **Sistema de Explosão:** Alterna o estado do iPhone 12 entre montado e desmontado para visualização interna.
* **Inspeção de Componentes:** Capacidade de pegar, rotacionar e examinar peças como Tela, Bateria, Placa-mãe e Câmeras.
* **Feedback Informativo:** HUD dinâmico que exibe o nome e a função de cada componente assim que são selecionados.

## 🛠️ Configuração Técnica
O projeto foi construído seguindo os requisitos técnicos para a plataforma Meta Quest:

***Engine:** Unity com Meta XR SDK configurado.
* **Build Settings:** Preparado para plataforma Android.
* **Interação:** Implementada via **Raycasting** para permitir testes tanto no PC (Editor) quanto no VR.
* **Input:** Suporte para Mouse (Clique esquerdo para interagir/pegar, clique direito para rotacionar inspeção) e movimentação com WASD.

### Scripts Principais:
1.  **`ExplodeController.cs`**: Gerencia as posições locais de cada peça para os estados "Normal" e "Explodido".
2.  **`GrabComponent.cs`**: Responsável pela mecânica de "Pick-up", permitindo segurar e rotacionar as peças em frente à câmera.
3.  **`ExplodeInteraction.cs`**: Controla a interface de Trigger que pergunta ao usuário se ele deseja abrir o aparelho.
4.  **`Raycast.cs`**: Sistema de mira e detecção de objetos interagíveis no cenário através da `interactableLayer`.
5.  **`ComponentInfo.cs`**: Armazena os metadados (nome e descrição) de cada peça do celular.

## 🏗️ O Ambiente Virtual

O cenário representa assitência técnica simples da cidade:
* **Bancada de Trabalho:** Onde o dispositivo e seus componentes são manipulados.
* **PC de Diagnóstico:** Um terminal que auxilia na leitura das informações das peças.
* **Cenário Imersivo:** Mesas e estantes ajudando na ambientação do player, para não parecer cenário de outro mundo.
* **Interações:** Uso de triggers e botões de UI para disparar a animação de explosão e exibição de painéis informativos.

## 🚀 Como Executar

1. Clone o repositório em sua máquina.
2. Abra o projeto na **Unity** (versão compatível com Meta XR SDK).
3. Abra a cena principal na pasta `Scenes`.
4. Pressione **Play** no Editor:
    * Use o mouse para mirar a crosshair (ponto na tela) nos objetos.
    * Ao entrar no campo do celular, um painel de UI aparecerá.
    * Clique em **"Sim"** para explodir o celular.
    * Clique e segure em uma peça para inspecioná-la.
    * Ao segura-la as informações serão mostradas em um PC ao lado.

## 📝 Processo de Criação e Dificuldades

**Desafios e Soluções:**
* **Gestão de Layers:** Foi necessário implementar uma lógica recursiva no `ExplodeController.cs` para garantir que todas as subpeças mudassem para a camada de interação apenas quando o celular estivesse aberto.
* **Sistema de Retorno:** Para que as peças voltassem ao lugar exato ao serem soltas, foi utilizado um dicionário no `Awake` para mapear as `localPositions` originais de cada Transform.
* **XR simulator:** Como o simulador não funcionava, muitas das interações foram feitas manualmente, então algumas poucas coisas devem ser mexidas, para que o script seja utilizado em um óculos VR em sua totalidade.
* **Dificuldade com scripts:** Por algum motivo os scripts vivem entrando em conflito, digo os do OpenXR com OculusXR, os do MetaSDK com o Unity.

## 🎓 Identificação
* **Aluno:** Eduardo Martins.
