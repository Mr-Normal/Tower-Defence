using UnityEngine;

public class RewardTable : MonoBehaviour
{
    public RewardSettings settings;
    public static RewardTable singleton;
    private ExposedProperty coins = ExposedProperty.GetOrCreate<int>("coins");
    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
        }
    }

    public void RewardKillEnemy()
    {
        singleton.coins.Set(GetCoins() + settings.coinsPerKill);
    }

    public static int GetCoins()
    {
        return singleton.coins.Value<int>();
    }

}
