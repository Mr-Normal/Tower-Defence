using UnityEngine;

public class ExposedPropertyEditorInt : MonoBehaviour
{
    public string propertyName;
    private ExposedProperty exposedProperty;
    private void Awake()
    {
        exposedProperty = ExposedProperty.GetOrCreate<int>(propertyName);
    }
    public void Add(int value)
    {
        exposedProperty.Add(value);
    }
}
