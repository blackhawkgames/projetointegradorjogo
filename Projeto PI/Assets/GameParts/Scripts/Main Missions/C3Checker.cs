using UnityEngine;
using UnityEngine.Events;

public class C3Checker : MonoBehaviour
{
    [Header("Todos os eventos")]
    public bool rota1 = false;
    public bool rota2 = false;
    public bool rota3 = false;
    public bool rota4 = false;
    public bool rota5 = false;
    public bool rota6 = false;
    public bool DesligouPC = false;

    [Header("Eventos")]
    public UnityEvent AposFinalizar;

    public void CompletarRota(int rota)
    {
        if (rota == 1) rota1 = true;
        else if (rota == 2) rota2 = true;
        else if (rota == 3) rota3 = true;
        else if (rota == 4) rota4 = true;
        else if(rota == 5) rota5 = true;
        else if(rota == 6) rota6 = true;

        VerificarFim();
    }

    public void VerificarFim()
    {
        if(rota1 && rota2 && rota3 && rota4 && rota5 && rota6)
        {
            AposFinalizar?.Invoke();
        }
    }

    public void ExitChecker()
    {
        if (!DesligouPC)
        {
            if(GameManager.Instance != null)
            {
                float valorFinalRisco = GameManager.Instance.risco + 3f;
                float valorFinalExposicao = GameManager.Instance.exposicao + 5f;

                GameManager.Instance.risco = valorFinalRisco;
                GameManager.Instance.exposicao = valorFinalExposicao;
            }       
        }
    }

    public void DesligarPC()
    {
        DesligouPC = true;
    }
}
