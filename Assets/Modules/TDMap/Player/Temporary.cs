using UnityEngine;

public class Temporary : MonoBehaviour
{
    public float liveTime = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, liveTime);
    }

}
