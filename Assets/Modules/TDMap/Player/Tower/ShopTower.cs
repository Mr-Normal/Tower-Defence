using UnityEngine;
using UnityEngine.Events;
using static SpawnerTower;

[RequireComponent(typeof(SpawnerTower))]
public class ShopTower : MonoBehaviour
{
    public UnityEvent onBuySuccess;
    public UnityEvent onBuyFail;
    public PriceSettings priceArrowTower;
    public PriceSettings priceBulletTower;
    private SpawnerTower spawnerTower;
    private ExposedProperty coins = ExposedProperty.GetOrCreate<int>("coins");

    private void Awake()
    {
        spawnerTower = GetComponent<SpawnerTower>();
    }

    public void TryBuyArrowTower()
    {
        TryBuy(TowerType.Arrow, priceArrowTower.price);
    }

    public void TryBuyBulletTower()
    {
        TryBuy(TowerType.Bullet, priceBulletTower.price);
    }

    private void TryBuy(TowerType type, int price)
    {
        if(coins.Value<int>()>= price)
        {
            spawnerTower.Spawn(type);
            coins.Add(-price);
            onBuySuccess.Invoke();
        }
        else
        {
            onBuyFail.Invoke();
        }
    }

}
