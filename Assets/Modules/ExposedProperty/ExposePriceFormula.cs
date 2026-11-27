using UnityEngine;

public class ExposePriceFormula : MonoBehaviour
{
    public PriceFormulaSettings priceSettings;
    public string propertyName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ExposedProperty.GetOrCreate<IFormulaLevelBased>(propertyName).Set(priceSettings);
        Debug.Log($"ExposedProperty PriceFormulaSettings {propertyName}");
    }
}
