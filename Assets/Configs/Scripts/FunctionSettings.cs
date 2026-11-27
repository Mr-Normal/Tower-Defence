using UnityEngine;

[CreateAssetMenu(fileName = "FunctionSettings", menuName = "Scriptable Objects/FunctionSettings")]
public class FunctionSettings : ScriptableObject
{
    [SerializeField] private AnimationCurve function;
    private CurveFixer curveFixer = new CurveFixer();
    [SerializeField] private LevelSettings levelSettings;
#if UNITY_EDITOR
    void OnValidate()
    {
        levelSettings.levelMax = Mathf.Max(levelSettings.levelMax, levelSettings.levelStart + 1);
        curveFixer.FixedCurve(function, levelSettings.levelStart, levelSettings.levelMax);
    }
#endif

    public virtual float Value(int level)
    {
        return function.Evaluate(level);
    }

}
