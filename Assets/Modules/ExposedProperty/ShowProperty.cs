using System;
using TMPro;
using UnityEngine;

public class ShowProperty : MonoBehaviour
{
    public string propertyName;
    public string layerName = "default";
    public TMP_Text text;
    private ExposedProperty property;
    public ValueType valueType;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switch (valueType)
        {
            case ValueType.String:
                property = ExposedProperty.GetOrCreate<string>(propertyName, layerName);
                break;
            case ValueType.Integer:
                property = ExposedProperty.GetOrCreate<int>(propertyName, layerName);
                break;
            case ValueType.Float:
                property = ExposedProperty.GetOrCreate<float>(propertyName, layerName);
                break;
            case ValueType.Timer:
                property = ExposedProperty.GetOrCreate<Timer>(propertyName, layerName);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    // Update is called once per frame
    void Update()
    {
        Refresh();
    }

    void Refresh()
    {
        switch (valueType)
        {
            case ValueType.String:
                text.text = property.Value<string>();
                break;
            case ValueType.Integer:
                text.text = property.Value<int>().ToString("#,##0");
                break;
            case ValueType.Float:
                text.text = property.Value<float>().ToString("#,##0.##");
                break;
            case ValueType.Timer:
                text.text = property.Value<Timer>().GetSeondsRemaining().ToString("#,##0.");
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public enum ValueType
    {
        String,
        Integer,
        Float,
        Timer
    }
}
