using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TimedEvent : MonoBehaviour
{
    [Header("Configuração do Timer")]
    [Tooltip("Tempo de espera em segundos antes de disparar o evento.")]
    [Min(0f)]
    [SerializeField] private float delayInSeconds = 2f;

    [Tooltip("Inicia a contagem automaticamente no Start.")]
    [SerializeField] private bool playOnStart = true;

    [Tooltip("Repete o evento continuamente após o intervalo.")]
    [SerializeField] private bool loop = false;

    [Tooltip("Usa tempo real (ignora Time.timeScale, útil para menus/pause).")]
    [SerializeField] private bool useUnscaledTime = false;

    [Header("Evento")]
    public UnityEvent onTimerComplete;

    private Coroutine _timerCoroutine;

    private void Start()
    {
        if (playOnStart)
        {
            StartTimer();
        }
    }

    public void StartTimer()
    {
        StopTimer();
        _timerCoroutine = StartCoroutine(RunTimer());
    }

    public void StopTimer()
    {
        if (_timerCoroutine != null)
        {
            StopCoroutine(_timerCoroutine);
            _timerCoroutine = null;
        }
    }

    public void SetDelayAndRestart(float newDelay)
    {
        delayInSeconds = Mathf.Max(0f, newDelay);
        StartTimer();
    }

    private IEnumerator RunTimer()
    {
        do
        {
            if (useUnscaledTime)
            {
                yield return new WaitForSecondsRealtime(delayInSeconds);
            }
            else
            {
                yield return new WaitForSeconds(delayInSeconds);
            }

            onTimerComplete?.Invoke();
        } while (loop);

        _timerCoroutine = null;
    }
}