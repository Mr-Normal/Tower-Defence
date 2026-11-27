using UnityEngine;

public class ExposePrice : MonoBehaviour
{
    public PriceSettings priceSettings;
    public string propertyName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ExposedProperty.GetOrCreate<int>(propertyName).Set(priceSettings.price);
        Debug.Log($"ExposedProperty {propertyName} changed to {priceSettings.price}");
    }

}
