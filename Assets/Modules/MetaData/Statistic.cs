using UnityEngine;

public class Statistic : MonoBehaviour
{
    private ExposedProperty maxWave = ExposedProperty.GetOrCreate<int>("statistic_wave_survived");
    private ExposedProperty kills = ExposedProperty.GetOrCreate<int>("statistic_kills");
    private ExposedProperty metaValue = ExposedProperty.GetOrCreate<int>("statistic_roundMetaValue");
    [SerializeField] private MetaCoinsSettings settings;

    private void Start()
    {
        maxWave.Set(0);
        kills.Set(0);
        metaValue.Set(0);
    }

    public void AddKill()
    {
        kills.Add(1);
    }

    public void AddWave()
    {
        maxWave.Add(1);
    }

    public void ReaclculateMetaValue()
    {
        metaValue.Set((int)CalculateMetaValue());
    }

    private float CalculateMetaValue()
    {
        return maxWave.Value<int>() * settings.moneyPerWave + kills.Value<int>() * settings.moneyPerKill;
    }
}
