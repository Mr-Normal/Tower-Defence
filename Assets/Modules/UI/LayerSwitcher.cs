using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class LayerSwitcher : MonoBehaviour
{
    public void SwitchTo(GameObject layer)
    {
        foreach (Transform child in transform) {
            child.gameObject.SetActive(child.gameObject.Equals(layer));
        }
    }
}
