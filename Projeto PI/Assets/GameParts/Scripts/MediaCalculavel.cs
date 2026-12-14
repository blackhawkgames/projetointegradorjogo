using TMPro;
using UnityEngine;

public class MediaCalculavel : MonoBehaviour
{
    private float valorfinal;
    public TextMeshProUGUI nota;
    public TextMeshProUGUI titulo;

    public string[] nomes;

    void Start()
    {
        CalcularResultados();
    }

    void CalcularResultados()
    {
        valorfinal = GameManager.Instance.risco + GameManager.Instance.exposicao;

        nota.text = valorfinal.ToString();
        titulo.text = NomeFinal(valorfinal);
    }


    private string nome;
    public string NomeFinal(float valorfinal)
    {
        if (valorfinal <= 15)
        {
            titulo.color = Color.blue;
            nome = nomes[0];
        }
        else if (valorfinal > 15 && valorfinal <= 40)
        {
            titulo.color = Color.darkGreen;
            nome = nomes[1];
        }
        else if (valorfinal > 40 && valorfinal <= 70)
        {
            titulo.color = Color.green;
            nome = nomes[2];
        }
        else if(valorfinal > 70 && valorfinal <= 105)
        {
            titulo.color = Color.yellow;
            nome = nomes[3];
        }
        else if(valorfinal > 105 &&  valorfinal <= 140)
        {
            titulo.color = Color.pink;
            nome = nomes[4];
        }
        else if(valorfinal > 140)
        {
            titulo.color = Color.red;
            nome = nomes[5];
        }


        return nome;
    }
}
