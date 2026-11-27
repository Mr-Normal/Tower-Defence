using UnityEngine;
using System;

[CreateAssetMenu(fileName = "PriceFormulaSettings", menuName = "Scriptable Objects/PriceFormulaSettings")]
public class PriceFormulaSettings
    : ScriptableObject, IFormulaLevelBased
{
    [SerializeField] private AnimationCurve price;
    private CurveFixer curveFixer = new CurveFixer();
    [SerializeField] LevelSettings levelSettings;

    private void OnValidate()
    {
        int levelMax = levelSettings.levelMax;
        int levelStart = levelSettings.levelStart;
        levelSettings.levelMax = Mathf.Max(levelStart, levelStart + 1);
        curveFixer.FixedCurve(price, levelStart, levelMax);
    }

    public float Value(float level)
    {
        if (level <= levelSettings.levelMax)
        {
            return price.Evaluate(level);
        }
        else
        {
            throw new ArgumentException("level > maxLevel");
        }
    }

}
