using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class LayerSwitcher : MonoBehaviour
{
    public GameObject eventSystem;
    private bool isNeedToUpdate = false;
    public void SwitchTo(GameObject layer)
    {
        foreach (Transform child in transform) {
            child.gameObject.SetActive(child.gameObject.Equals(layer));
        }
        isNeedToUpdate = true;
    }
    private void Update()
    {
        if (isNeedToUpdate)
        {
            //Костыль для исправления бага с отключением EventSystem
            eventSystem.SetActive(false);
            eventSystem.SetActive(true);
            isNeedToUpdate = false;
        }
    }
}
