using UnityEngine; // Importa a biblioteca base da Unity para usar comandos como MonoBehaviour e Transform

public class CameraMove : MonoBehaviour // Define a classe que será anexada ao objeto da câmera
{
    // --- Variáveis de Configuração ---
    public float sensibilidade = 2f;    // Define a velocidade de resposta do mouse (ajustável no Inspector)
    public Transform corpoJogador;     // Referência ao Transform do personagem (para girar o corpo junto com a câmera)
    private float rotacaoX = 0f;       // Armazena o ângulo acumulado da rotação vertical (cima/baixo)
    public bool canRotate = true;      // Chave liga/desliga que permite ou bloqueia a rotação (útil para menus)

    // O Start é executado apenas uma vez quando o script inicia
    void Start()
    {
        // Bloqueia o mouse no centro da janela do jogo para ele não sair da tela
        Cursor.lockState = CursorLockMode.Locked;
        // Esconde a seta do mouse durante o gameplay
        Cursor.visible = false;
    }

    // O Update é executado em todos os frames do jogo
    void Update()
    {
        // Verifica se a rotação está permitida no momento
        if(canRotate == true)
        {
            // Captura o deslocamento horizontal do mouse e multiplica pela sensibilidade
            float mouseX = Input.GetAxis("Mouse X") * sensibilidade;
            // Captura o deslocamento vertical do mouse e multiplica pela sensibilidade
            float mouseY = Input.GetAxis("Mouse Y") * sensibilidade;

            // --- Rotação Vertical (Câmera) ---
            // Subtrai o movimento do mouse da variável de rotação (inverte o valor para o movimento ser natural)
            rotacaoX -= mouseY;
            // Garante que o jogador não gire a cabeça 360º, limitando entre olhar direto para o chão ou para o céu
            rotacaoX = Mathf.Clamp(rotacaoX, -90f, 90f); 
            // Aplica a rotação apenas no eixo X do objeto onde este script está (a própria câmera)
            transform.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);

            // --- Rotação Horizontal (Jogador) ---
            // Gira o corpo do jogador em torno do eixo Y (cima), fazendo-o olhar para os lados
            corpoJogador.Rotate(Vector3.up * mouseX);
        }
    }
}