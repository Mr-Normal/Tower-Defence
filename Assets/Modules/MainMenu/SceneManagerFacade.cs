using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerFacade : MonoBehaviour, ISceneSwither
{
    public void SwitchTo(SceneNames sceneName)
    {
        SwitchTo(sceneName.ToString());
    }
    
    public void RestartCurrent()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        ClearExposedProperties("default");
    }

    public void SwitchTo(string sceneName)
    {
        if (!IsActiveScene(sceneName))
        {
            SceneManager.LoadScene(sceneName);
            ClearExposedProperties("default");
        }
    }

    public void ClearExposedProperties(string layerName)
    {
        ExposedProperty.ClearLayer(layerName);
    }

    private bool IsActiveScene(string sceneName)
    {
        if(SceneManager.GetActiveScene() == null) { return false; }
        return SceneManager.GetActiveScene().name.ToLower().Equals(sceneName.ToLower());
    }

}
