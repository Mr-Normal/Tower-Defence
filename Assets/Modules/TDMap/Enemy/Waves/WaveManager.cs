using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Level))]
[RequireComponent (typeof(WaveFactory))]
[RequireComponent (typeof(Wave))]
public class WaveManager : MonoBehaviour
{
    private Wave wave;
    private WaveFactory waveFactory;
    public UnityEvent onAllWavesEnd;
    public Level level;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveFactory = GetComponent<WaveFactory> ();
        wave = GetComponent<Wave> ();
        StartLevel();
    }

    public void NextLevel()
    {
        if(!level.TryLevelUp())
        {
            onAllWavesEnd.Invoke ();
        }
        else
        {
            StartLevel();
        }
    }

    private void StartLevel()
    {
        WaveFactory.WaveData waveData = waveFactory.GetLevel(level.Value);
        wave.Restart(waveData.maxUnits, waveData.secondsToRest, waveData.timeToSpawnSeconds);
    }

}
