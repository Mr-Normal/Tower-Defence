using UnityEngine;

public class ExposeLevel : MonoBehaviour
{
    public Level level;
    public string propertyName;
    private ExposedProperty exposedProperty;

    private void Start()
    {
        exposedProperty = ExposedProperty.GetOrCreate<int>(propertyName);
    }

    // Update is called once per frame
    void Update()
    {
        exposedProperty.Set<int>(level.Value);
    }
}
