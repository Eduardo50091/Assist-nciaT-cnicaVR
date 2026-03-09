using UnityEngine;
using System.Collections.Generic;

public class ExplodeController : MonoBehaviour
{
    // Classe auxiliar para configurar cada peça individualmente no Inspector da Unity
    [System.Serializable]
    public class ConfigPiece
    {
        public string pieceName;          // Nome identificador da peça (ex: "Motor", "Parafuso")
        public Transform pieceTransform;  // O componente Transform do objeto que será movido
        public Vector3 explodePosition;   // A posição local de destino quando o objeto "explodir"
    }

    // Camada (Layer) original do objeto (geralmente a 'Default' ou 0)
    public int OriginalLayer = 0;
    
    // Camada para quando a peça estiver afastada (útil para habilitar interações de clique apenas na explosão)
    public int interactLayer = 3;

    // Lista contendo todas as peças configuradas e seus respectivos destinos
    public List<ConfigPiece> PieceList;
    
    // Controle interno para saber se o objeto está atualmente no estado de explosão ou não
    private bool itsExplode = false;
    
    // Dicionário para armazenar a posição inicial (local) de cada Transform, para que saibamos como voltar
    private Dictionary<Transform, Vector3> OriginalPosition = new Dictionary<Transform, Vector3>();

    // Executado quando o script é carregado, antes do primeiro frame
    void Awake()
    {
        // Percorre a lista configurada para salvar a posição atual de cada peça
        foreach (var piece in PieceList)
        {
            if(piece.pieceTransform != null)
            {
                // Mapeia o Transform da peça à sua posição local exata no momento em que o jogo inicia
                OriginalPosition[piece.pieceTransform] = piece.pieceTransform.localPosition;
                
                // Log para confirmar que o sistema registrou o ponto de retorno da peça
                Debug.Log("Posição original salva para: " + piece.pieceName + " em " + OriginalPosition[piece.pieceTransform]);
            }
        }
    }

    // Função principal: alterna entre o estado de explosão e o estado montado
    public void ToggleExplode()
    {
        // Inverte o valor booleano (se era true vira false, e vice-versa)
        itsExplode = !itsExplode;

        foreach (var piece in PieceList)
        {
            if (piece.pieceTransform != null)
            {
                // Se itsExplode for true, o destino é a explodePosition. Se for false, volta para a OriginalPosition.
                Vector3 destiny = itsExplode ? piece.explodePosition : OriginalPosition[piece.pieceTransform];
                
                // Aplica a nova posição local à peça
                piece.pieceTransform.localPosition = destiny;
                
                // Altera a Layer da peça e de todos os seus filhos para refletir o novo estado (interação ou padrão)
                SetLayerRecursively(piece.pieceTransform.gameObject, itsExplode ? interactLayer : OriginalLayer);
                
                Debug.Log("Movendo peça: " + piece.pieceName + " para " + destiny);
            }
        }
    }

    // Função auxiliar recursiva para garantir que todos os sub-objetos da peça também mudem de Layer
    private void SetLayerRecursively(GameObject obj, int newLayer)
    {
        // Altera a Layer do objeto atual
        obj.layer = newLayer;
        
        // Entra em cada "filho" do objeto e chama esta mesma função (recursividade)
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }

    // Método público simples que permite a outros scripts consultarem se o objeto está explodido no momento
    public bool IsExploded()
    {
        return itsExplode;
    }
}