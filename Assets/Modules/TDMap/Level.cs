using System;
using UnityEngine;
using UnityEngine.Events;

public class Level : MonoBehaviour
{
    public new string name;
    private int level = 1;
    public LevelSettings levelSettings;
    public UnityEvent onLevelUp;
    public UnityEvent onLevelMax;
    public UnityEvent onLevelUpEnable;
    public UnityEvent onLevelUpDisable;

    private void Awake()
    {
        level = levelSettings.levelStart;
    }

    public bool TryLevelUp()
    {
        if(!IsLevelMax)
        {
            level++;
            onLevelUp.Invoke();
            return true;
        }
        if (IsLevelMax)
        {
            onLevelMax.Invoke();
        }
        return false;
    }

    private void Update()
    {
        if (IsLevelMax)
        {
            onLevelUpDisable.Invoke();
        }
        else
        {
            onLevelUpEnable.Invoke();
        }
    }

    public void LevelUp()
    {
        TryLevelUp();
    }

    public int Value
    {
        get { return level; }
    }

    public int LevelMax
    {
        get { return levelSettings.levelMax; }
    }

    public bool IsLevelMax
    {
        get { return level == LevelMax; }
    }
}
