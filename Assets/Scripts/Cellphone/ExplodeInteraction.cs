using UnityEngine; // Biblioteca base do Unity para funcionalidades essenciais.
using UnityEngine.UI; // Necessária para manipular componentes de UI padrão, como o 'Button'.
using TMPro; // Biblioteca do TextMeshPro, usada para manipulação de textos avançados.

public class ExplodeInteraction : MonoBehaviour
{
    [Header("Configurações de UI")] // Organiza visualmente o Inspector do Unity com um título.
    public GameObject buttonPainel; // O container (pai) que agrupa os botões e o texto da pergunta.
    public Button buttonYes; // Referência ao botão de confirmação (Sim).
    public Button buttonNot; // Referência ao botão de cancelamento (Não).
    public TextMeshProUGUI ask; // O componente de texto que exibirá a pergunta dinâmica ao jogador.

    [Header("Referência de Explosão")] // Outro cabeçalho para organização no Inspector.
    public ExplodeController ExplodeController; // Referência ao script que realmente executa a animação/lógica de explosão.
    private bool alreadyInterected = false; // Flag (bandeira) para evitar que a interação dispare múltiplas vezes sem necessidade.

    // Start é chamado antes do primeiro frame de atualização do jogo.
    void Start()
    {
        // Verifica se o painel foi atribuído para evitar erros de "Null Reference".
        if(buttonPainel != null)
        {
            buttonPainel.SetActive(false); // Garante que a interface comece escondida.
            // Adiciona "ouvintes" aos botões: quando clicados, executam as funções especificadas abaixo.
            buttonYes.onClick.AddListener(OnConfirmExplode);
            buttonNot.onClick.AddListener(OnRefuseExplode);
        }
    }

    // Chamado automaticamente quando outro objeto com Collider (Trigger) entra na área deste objeto.
    private void OnTriggerEnter(Collider other)
    {
        // Verifica se quem entrou tem a tag "Player" e se o jogador já não terminou uma interação recente.
        if(other.CompareTag("Player") && !alreadyInterected)
        {
            UpdateText(); // Atualiza o texto (Montar ou Desmontar) antes de mostrar o painel.
            buttonPainel.SetActive(true); // Exibe o painel de botões na tela.
        }
    }

    // Chamado automaticamente quando o objeto sai da área do Collider (Trigger).
    private void OnTriggerExit(Collider other)
    {
        // Se o jogador se afastar da área de interação:
        if(other.CompareTag("Player"))
        {
            buttonPainel.SetActive(false); // Esconde o painel de interface.
            alreadyInterected = false; // Reseta a flag para permitir uma nova interação ao voltar.
        }
    }

    // Função executada quando o botão "Sim" (buttonYes) é clicado.
    void OnConfirmExplode()
    {
        Debug.Log("Botão SIM detectado pelo script de Interação!"); // Log para depuração no console.
        // Verifica se a referência ao controlador de explosão existe.
        if(ExplodeController != null)
        {
            ExplodeController.ToggleExplode(); // Alterna o estado da peça (explode ou retrai).
        }
        else
        {
            // Aviso de erro crítico caso o desenvolvedor esqueça de arrastar o script no Inspector.
            Debug.LogError("ERRO: O campo ExplodeScript está VAZIO no Inspector!");
        }
        InterectEnd(); // Finaliza a interação visual.
    }

    // Função executada quando o botão "Não" (buttonNot) é clicado.
    void OnRefuseExplode()
    {
        InterectEnd(); // Simplesmente fecha o painel sem realizar nenhuma ação no objeto.
    }

    // Função auxiliar para evitar repetição de código (limpeza de estado).
    void InterectEnd()
    {
        buttonPainel.SetActive(false); // Esconde o painel de interface.
        alreadyInterected = true; // Marca que a interação foi concluída para este ciclo de entrada no trigger.
    }

    // Lógica para mudar o texto da UI dependendo do estado atual da peça.
    void UpdateText()
    {
        // Verifica se as referências necessárias estão presentes para evitar erros.
        if(ExplodeController != null && ask != null)
        {
            // Pergunta ao controlador se a peça já está no estado "explodido".
            if(ExplodeController.IsExploded())
            {
                ask.text = "Montar peça?"; // Se está aberto, oferece a opção de fechar/montar.
            }
            else {
                ask.text = "Desmontar a peça?"; // Se está fechado, oferece a opção de abrir/desmontar.
            }
        }
    }
}