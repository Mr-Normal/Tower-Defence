using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ExposedProperty
{
    private static Dictionary<string, Layer> layerDictionary = new Dictionary<string, Layer>();
    [SerializeField] private string name;
    public string description = "Нет описания";
    private object value;

    private ExposedProperty(string name)
    {
        this.name = name;
    }

    public static ExposedProperty GetOrCreate<T>(string uniqueName, string layerName = "default")
    {
        if (!layerDictionary.ContainsKey(layerName))
        {
            layerDictionary.Add(layerName, new Layer(layerName));
        }
        Layer layer = layerDictionary[layerName];
        layer.TryAddNewProperty(uniqueName, default(T));
        return layer.Get(uniqueName);
    }

    public static void ClearLayer(string layerName)
    {
        layerDictionary[layerName] = new Layer(layerName);
    }

    public int Add(int value)
    {
        Set(Value<int>() + value);
        return value;
    }

    public T Value<T>()
    {
        if(value is T)
        {
            return (T)value;
        }
        if(value == null)
        {
            throw new InvalidCastException($"Значение {name} (ExposedProperty) == null");
        }
        throw new InvalidCastException($"Значение {name} ExposedProperty (тип: {value.GetType()}) не является типом {typeof(T).Name}");
    } 

    public float Float
    {
        get { return Convert.ToSingle(value); }
    }

    public int Int
    {
        get { return Convert.ToInt32(value); }
    }


    public void Set<T>(T value)
    {
        this.value = value;
    }

    public string Name
    {
        get { return name; }
    }

    private class Layer
    {
        public string Name { get; }
        private Dictionary<string, ExposedProperty> properties = new Dictionary<string, ExposedProperty>();
        public Layer(string name) { 
            Name = name;
        }

        public ExposedProperty Get(string name)
        {
            return properties[name];
        }

        public void Add(string name, ExposedProperty value) {
            properties.Add(name, value);
        }

        public void TryAddNewProperty<T>(string uniqueName, T value)
        {
            if (!properties.ContainsKey(uniqueName))
            {
                properties.Add(uniqueName, new ExposedProperty(uniqueName));
                properties[uniqueName].value = value;
            }
        }

    }
}
