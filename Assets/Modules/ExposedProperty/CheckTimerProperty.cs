using UnityEngine;
using UnityEngine.Events;
using System;

public class CheckTimerProperty : CheckNumberProperty
{

    public override void Awake()
    {
        ExposedProperty = ExposedProperty.GetOrCreate<Timer>(PropertyName);
    }

    public override float GetValue()
    {
        return ExposedProperty.Value<Timer>().GetSeondsRemaining();
    }
}
