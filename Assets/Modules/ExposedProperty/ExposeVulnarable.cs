using UnityEngine;

public class ExposeVulnarable : MonoBehaviour
{
    private ExposedProperty propertyHP;
    private ExposedProperty propertyHPMax;
    [SerializeField] private string propertyHPName;
    [SerializeField] private string propertyMaxHPName;
    [SerializeField] private Vulnerable vulnerable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        propertyHP = ExposedProperty.GetOrCreate<int>(propertyHPName);
        propertyHPMax = ExposedProperty.GetOrCreate<int>(propertyMaxHPName);
    }

    // Update is called once per frame
    void Update()
    {
        propertyHP.Set(vulnerable.hp);
        propertyHPMax.Set(vulnerable.maxhp);
    }
}
