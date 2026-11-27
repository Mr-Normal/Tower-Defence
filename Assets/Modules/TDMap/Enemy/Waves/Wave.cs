using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class Wave:MonoBehaviour
{
    public float secondsForRest = 10;
    private ExposedProperty timer = ExposedProperty.GetOrCreate<Timer>("timeForRest");
    public UnityEvent onStart;
    public UnityEvent onEnd;
    public Spawner spawner;
    private bool isEndInvokedOnce;
    private bool isTimeForRest;

    private void Awake()
    {
        timer.Set(new Timer(10));
    }

    public void StartRestingTime()
    {
        timer.Value<Timer>().secondsToExpire = secondsForRest;
        timer.Value<Timer>().Start();
        isTimeForRest = true;
    }

    public void Restart(int enemyMax, float secondsForRest, float spawnTimeSeconds)
    {
        spawner.spawnTimeSeconds = spawnTimeSeconds;
        spawner.spawnCountMax = enemyMax;
        spawner.Restart();
        isEndInvokedOnce = false;
        isTimeForRest = false;
        onStart.Invoke();
    }

    private void Update()
    {
        if (isTimeForRest && timer.Value<Timer>().IsFinished && !isEndInvokedOnce)
        {
            isEndInvokedOnce = true;
            onEnd.Invoke();
        }
    }
}
