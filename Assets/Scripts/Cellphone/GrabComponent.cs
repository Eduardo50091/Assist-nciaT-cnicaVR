using UnityEngine;

public class GrabComponent : MonoBehaviour
{
    // Distância à frente da câmera onde o objeto ficará posicionado enquanto segurado
    private float grabDistance = 1.5f; 
    // Filtro para definir quais camadas de objetos podem ser interagidas (ex: Camada "Interatível")
    public LayerMask interactableLayer; 
    // Referência ao transform do objeto que está sendo segurado no momento
    private Transform grabbedObject = null; 
    // Armazena a posição original do objeto antes de ser pego, para devolvê-lo ao lugar certo
    private Vector3 positionBeforeGrab; 
    // Armazena a rotação original do objeto antes de ser pego
    private Quaternion rotationBeforeGrab; 
    // Armazena quem era o "pai" original do objeto na hierarquia da Unity
    private Transform originalParent; 
    // Referência a outro script que controla a câmera (usado para travar a rotação da visão)
    public CameraMove scriptCamera; 
    // Referência ao painel de UI que exibe as informações do objeto
    public GameObject infoPanel; 
    // Referência ao componente de texto para o título do objeto (TextMeshPro)
    public TMPro.TextMeshProUGUI titleText; 
    // Referência ao componente de texto para a descrição do objeto (TextMeshPro)
    public TMPro.TextMeshProUGUI descriptionText; 

    // O Update roda a cada frame do jogo
    void Update()
    {
        // Verifica se o botão esquerdo do mouse (0) foi pressionado neste frame
        if(Input.GetMouseButtonDown(0))
        {
            // Tenta realizar a ação de pegar um objeto
            TryGrab();
        }

        // Se houver um objeto sendo segurado...
        if(grabbedObject != null)
        {
            // Permite a rotação/inspeção do objeto
            HandleInspection();
            // Se soltar o botão esquerdo do mouse, libera o objeto
            if (Input.GetMouseButtonUp(0))
            {
                ReleaseObject();
            }
        }

        // Verificação redundante de segurança: se soltar o botão e o objeto ainda constar como pego, solta-o
        if(Input.GetMouseButtonUp(0) && grabbedObject != null)
        {
            ReleaseObject();
        }
    }

    void TryGrab()
    {
        // Cria um raio que parte exatamente do centro da tela (0.5, 0.5) da câmera principal
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // Dispara o raio fisicamente no mundo até 5 metros, filtrando apenas pela camada definida
        if(Physics.Raycast(ray, out hit, 5f, interactableLayer))
        {
            // Define o objeto atingido pelo raio como o objeto segurado
            grabbedObject = hit.transform;
            // Tenta buscar um componente de dados chamado "ComponentInfo" no objeto atingido
            ComponentInfo info = grabbedObject.GetComponent<ComponentInfo>();
            
            // Se o objeto tiver informações, atualiza os textos da interface (UI)
            if(info != null)
            {
                titleText.text = info.nameComponent;
                descriptionText.text = info.ComponentDescription;
            }

            // Salva o estado atual (posição, rotação e pai) para restaurar depois
            positionBeforeGrab = grabbedObject.localPosition;
            rotationBeforeGrab = grabbedObject.localRotation;
            originalParent = grabbedObject.parent;

            // Torna o objeto um "filho" deste script (geralmente anexado à câmera) para ele seguir o movimento
            grabbedObject.SetParent(transform, false);
            // Posiciona o objeto à frente da câmera conforme a distância definida
            grabbedObject.localPosition = new Vector3(0, 0, grabDistance);
            // Reseta a rotação do objeto para ficar "de frente" para o jogador
            grabbedObject.localRotation = Quaternion.identity;

            // Log no console para fins de debug
            Debug.Log("Pegou o componente: " + grabbedObject.name);
        }
    }

    // Método para suavizar o movimento do objeto até a posição de seguro (não chamado no Update original)
    void HoldObject()
    {
        Vector3 targetPos = new Vector3(0, 0, grabDistance);
        // Usa interpolação linear (Lerp) para mover o objeto suavemente até o alvo
        grabbedObject.localPosition = Vector3.Lerp(grabbedObject.localPosition, targetPos, Time.deltaTime * 10f);
    }

    void ReleaseObject()
    {
        // Se houver um script de câmera, permite que o jogador volte a girar a visão livremente
        if(scriptCamera != null)
        {
            scriptCamera.canRotate = true;
        }

        // Devolve o objeto para o seu pai original na hierarquia
        grabbedObject.SetParent(originalParent);
        // Restaura a posição e rotação que o objeto tinha antes de ser interagido
        grabbedObject.localPosition = positionBeforeGrab;
        grabbedObject.localRotation = rotationBeforeGrab;
        // Limpa a referência para indicar que não há mais nada sendo segurado
        grabbedObject = null;
    }

    void HandleInspection()
    {
        // Se o botão direito (1) for pressionado, desabilita a rotação da câmera para focar no objeto
        if(Input.GetMouseButtonDown(1))
        {
            if(scriptCamera != null)
            {
                scriptCamera.canRotate = false;
            }
        }

        // Enquanto o botão direito estiver segurado, permite girar o objeto no eixo X e Y do mouse
        if(Input.GetMouseButton(1))
        {
            // Calcula a velocidade da rotação baseada no movimento do mouse e no tempo entre frames
            float rotX = Input.GetAxis("Mouse X") * 200f * Time.deltaTime;
            float rotY = Input.GetAxis("Mouse Y") * 200f * Time.deltaTime;

            // Aplica a rotação no objeto em relação ao espaço do mundo
            grabbedObject.Rotate(Vector3.up, -rotX, Space.World);
            grabbedObject.Rotate(Vector3.right, rotY, Space.World);
        }

        // Quando soltar o botão direito, devolve o controle de rotação para a câmera
        if(Input.GetMouseButtonUp(1))
        {
            if(scriptCamera != null) scriptCamera.canRotate = true;
        }
    }
}