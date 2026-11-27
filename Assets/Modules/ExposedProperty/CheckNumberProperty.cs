using System;
using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.Rendering.DebugUI;

public class CheckNumberProperty : MonoBehaviour
{
    [SerializeField] private string propertyName;
    [SerializeField] private float valueThreshold;
    [SerializeField] private Operator _operator;
    [SerializeField] UnityEvent onCheckSuccess;
    [SerializeField] UnityEvent onCheckFailed;
    private ExposedProperty property;

    public virtual void Awake()
    {
        ExposedProperty = ExposedProperty.GetOrCreate<object>(PropertyName);
    }

    // Update is called once per frame
    void Update()
    {
        float value = GetValue();
        switch (_operator)
        {
            case Operator.Less:
                TryInvoke(value < Threashold);
                break;
            case Operator.More:
                TryInvoke(value > Threashold);
                break;
            case Operator.EqualInt:
                TryInvoke(IsEqualInt(value, Threashold));
                break;
            case Operator.LessOrEqualInt:
                TryInvoke(IsEqualInt(value, Threashold) || value < Threashold);
                break;
            case Operator.MoreOrEqualInt:
                TryInvoke(IsEqualInt(value, Threashold) || value > Threashold);
                break;

            default:
                throw new NotImplementedException();
        }
    }

    private bool IsEqualInt(float a, float b)
    {
        return ((int)a).Equals((int)b);
    }

    public string PropertyName {  get { return propertyName; } }

    public ExposedProperty ExposedProperty { get { return property; }  set { property = value; } }

    public virtual float GetValue()
    {
        return ExposedProperty.Float;
    }

    public float Threashold
    {
        get { return valueThreshold; }
        set {  valueThreshold = value; }
    }

    private void TryInvoke(bool isInvoke)
    {
        if (isInvoke)
        {
            onCheckSuccess.Invoke();
        }
        else
        {
            onCheckFailed.Invoke();
        }
    }

    public enum Operator
    {
        More,
        Less,
        EqualInt,
        LessOrEqualInt,
        MoreOrEqualInt,
    }
}
