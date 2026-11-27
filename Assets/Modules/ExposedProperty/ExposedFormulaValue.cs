using UnityEngine;
using System;

public class ExposedFormulaValue : MonoBehaviour
{
    [SerializeField] private string valuePropertyName;
    [SerializeField] private ValueType valueType;
    private ExposedProperty formulaValue;
    [SerializeField] private Level level;
    [SerializeField] private PriceFormulaSettings formula;

    private void Start()
    {
        switch (valueType)
        {
            case ValueType.Float:
                formulaValue = ExposedProperty.GetOrCreate<float>(valuePropertyName);
                break;
            case ValueType.Integer:
                formulaValue = ExposedProperty.GetOrCreate<int>(valuePropertyName);
                break;
            default:
                throw new NotImplementedException();
        }
        Refresh();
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
            case ValueType.Float:
                formulaValue.Set(formula.Value(level.Value));
                break;
            case ValueType.Integer:
                formulaValue.Set((int)formula.Value(level.Value));
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public enum ValueType
    {
        Float,
        Integer
    }
}
