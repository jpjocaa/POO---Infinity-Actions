using UnityEngine;
using UnityEngine.UI;

public class MenuImage : MonoBehaviour
{
    
    [SerializeField] private Sprite[] PossibleImages;
    [SerializeField] private Image fundo;

    void Start()
    {
        if (PossibleImages != null && PossibleImages.Length > 0 && fundo != null)
        {
            // Sorteia um número entre 0 e o tamanho total da lista
            int indiceAleatorio = Random.Range(0, PossibleImages.Length);
            
            // Aplica o sprite sorteado no componente Image
            fundo.sprite = PossibleImages[indiceAleatorio];
        }
    }

   
}
