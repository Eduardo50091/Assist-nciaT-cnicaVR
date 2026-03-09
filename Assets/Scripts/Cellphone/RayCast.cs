using UnityEngine; // Importa o núcleo da Unity (Transform, Physics, Vector3, etc.)
using UnityEngine.UI; // Importa o sistema de interface de usuário (necessário para o componente Image e Button)

public class Raycast : MonoBehaviour // Define a classe que será anexada a um GameObject na cena
{
    // Define o comprimento máximo do "raio" invisível em metros (unidades da Unity)
    public float interactionDistance = 5f; 

    // Filtra quais objetos o raio deve detectar, ignorando o resto (configurado via Editor)
    [SerializeField] private LayerMask interactableLayer; 

    // Referência ao componente de imagem que serve como mira (feedback visual para o jogador)
    [SerializeField] private Image crosshair; 

    void Update() // Método executado uma vez por frame (ideal para monitorar inputs e física contínua)
    {
        // Cria um raio que parte da câmera e atravessa exatamente o centro da tela (x:0.5, y:0.5)
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        // Estrutura que armazenará todas as informações do que o raio colidir (nome, posição, distância)
        RaycastHit hit;

        // Dispara o raio físico. Retorna 'true' se colidir com algo dentro da distância e na camada correta
        if (Physics.Raycast(ray, out hit, interactionDistance, interactableLayer))
        {
            // Se o raio atingiu um alvo válido, muda a cor da mira para verde (feedback de "interagível")
            crosshair.color = Color.green;

            // Verifica se o jogador pressionou o botão esquerdo do mouse (índice 0) neste frame
            if (Input.GetMouseButtonDown(0))
            {
                // Exibe no Console o nome do objeto atingido para fins de depuração (debug)
                Debug.Log("Raycast atingiu algo: " + hit.collider.name);

                // Tenta encontrar um componente de 'Button' no objeto atingido ou em seus "pais" na hierarquia
                Button btn = hit.collider.GetComponentInParent<Button>();

                // Se um componente de botão foi encontrado (não é nulo)
                if (btn != null)
                {
                    Debug.Log("Botão de UI encontrado! Invocando clique...");
                    
                    // Dispara manualmente os eventos registrados no OnClick() do botão de interface
                    btn.onClick.Invoke();
                }
            }
        }
        else
        {
            // Se o raio não estiver tocando em nada da 'interactableLayer', a mira volta a ser branca
            crosshair.color = Color.white;
        }
    }
}