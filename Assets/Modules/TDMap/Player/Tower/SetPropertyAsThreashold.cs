using System;
using UnityEngine;

[RequireComponent (typeof(CheckNumberProperty))]
public class SetPropertyAsThreashold : MonoBehaviour
{
    [SerializeField] private string propertyName;
    private CheckNumberProperty checkNumberProperty;
    private ExposedProperty exposedProperty;
    [SerializeField] private PropertyType propertyType;

    private void Awake()
    {
        checkNumberProperty = GetComponent<CheckNumberProperty> ();
        exposedProperty = Property();
    }

    private ExposedProperty Property()
    {
        switch (propertyType)
        {
            case PropertyType.Float: return ExposedProperty.GetOrCreate<float>(propertyName);
            case PropertyType.Int: return ExposedProperty.GetOrCreate<int>(propertyName);
            default: throw new NotSupportedException ();
        }
    }

    private float Value
    {
        get
        {
            switch (propertyType)
            {
                case PropertyType.Float: return exposedProperty.Value<float>();
                case PropertyType.Int: return exposedProperty.Value<int>();
                default: throw new NotSupportedException();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        checkNumberProperty.Threashold = Value;
    }

    public enum PropertyType
    {
        Int,
        Float
    }
}
