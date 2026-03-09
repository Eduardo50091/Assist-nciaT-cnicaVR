using UnityEngine; // Importa a biblioteca base da Unity para acessar classes como MonoBehaviour

public class PlayerMove : MonoBehaviour // Define a classe que será anexada ao objeto do jogador
{
    // Variáveis públicas aparecem no Inspector do Unity para ajuste fácil
    public float velocidade = 5f; // Define a velocidade de caminhada do jogador
    public float gravidade = -9.81f; // Define a força da gravidade (valor padrão da Terra)
    
    // Variáveis privadas para controle interno do script
    private CharacterController controller; // Referência ao componente que lida com colisões e movimento
    private Vector3 velocidadeVertical; // Armazena o deslocamento no eixo Y (pulo e queda)

    // Start é chamado uma vez quando o objeto é ativado na cena
    void Start()
    {
        // Busca e armazena o componente CharacterController que deve estar no mesmo objeto
        controller = GetComponent<CharacterController>();
    }

    // Update é chamado uma vez por frame (quadro) do jogo
    void Update()
    {
        Mover(); // Chama a função personalizada de deslocamento horizontal
        AplicarGravidade(); // Chama a função que lida com a queda e física vertical
    }

    void Mover()
    {
        // Captura input do teclado (WASD ou setas) retornando valores entre -1 e 1
        float horizontal = Input.GetAxis("Horizontal"); // A/D ou Seta Esquerda/Direita
        float vertical = Input.GetAxis("Vertical"); // W/S ou Seta Cima/Baixo

        // Calcula a direção baseada na orientação local do personagem (para onde ele está olhando)
        Vector3 direcao = transform.right * horizontal + transform.forward * vertical;

        // Executa o movimento horizontal multiplicando por velocidade e Time.deltaTime (para ser independente do FPS)
        controller.Move(direcao * velocidade * Time.deltaTime);
    }

    void AplicarGravidade()
    {
        // Verifica se o personagem está tocando o solo através do controller
        if (controller.isGrounded && velocidadeVertical.y < 0)
        {
            // Reseta a velocidade de queda, mas mantém um pequeno valor negativo para garantir o contato com o chão
            velocidadeVertical.y = -2f; 
        }

        // Soma a aceleração da gravidade ao longo do tempo no eixo Y
        velocidadeVertical.y += gravidade * Time.deltaTime;
        
        // Aplica o movimento vertical acumulado ao CharacterController
        controller.Move(velocidadeVertical * Time.deltaTime);
    }
}