using UnityEngine;

[RequireComponent (typeof(Vulnerable))]
public class LevelBasedHP : MonoBehaviour
{
    [SerializeField] private FunctionSettings functionDeltaHitpoints;
    [SerializeField] private Level level;
    private Vulnerable vulnerable;
    private void Awake()
    {
        vulnerable = GetComponent<Vulnerable>();
    }
    public void OnLevelUp()
    {
        vulnerable.hp += (int)functionDeltaHitpoints.Value(level.Value);
        vulnerable.maxhp += (int)functionDeltaHitpoints.Value(level.Value);
    }
}
