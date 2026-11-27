using System;
using UnityEngine;

[RequireComponent(typeof(Level))]
public class WaveFactory : MonoBehaviour
{
    [SerializeField] private FunctionSettings curveTimeToSpawn;
    [SerializeField] private FunctionSettings maxUnits;
    [SerializeField] private FunctionSettings secondsToRest;
    [SerializeField] private Level level;

    public WaveData GetLevel(int level)
    {
        WaveData wave = GetNew(level);
        //wave.secondsToRest
        return wave;
    }

    private WaveData GetNew(int level)
    {
        return new WaveData(curveTimeToSpawn.Value(level), (int)maxUnits.Value(level), secondsToRest.Value(level));
    }

    [Serializable]
    public class WaveData
    {
        public float timeToSpawnSeconds;
        public int maxUnits;
        public float secondsToRest;

        public WaveData(float timeToSpawnSeconds, int maxUnits, float secondsToRest)
        {
            this.timeToSpawnSeconds = timeToSpawnSeconds;
            this.maxUnits = maxUnits;
            this.secondsToRest = secondsToRest;
        }
    }

}
