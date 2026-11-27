using System.Collections.Generic;
using UnityEngine;

public class SpawnPerimeter : MonoBehaviour
{
    public Transform rectCornerLeftBottom;
    public Transform rectCornerRightUp;
    public float height = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public Vector3 GetRndPosition()
    {
        Vector3 offset = rectCornerLeftBottom.position;
        Vector3 rightCorner = rectCornerRightUp.position - offset;
        Vector3 localPosition = Vector3.zero;
        int rectSide = Rnd.Int(1, 4);
        float sidePrecent = Rnd.Float(0, 1);
        switch (rectSide)
        {
            case 1:
                localPosition = new Vector3(rightCorner.x * sidePrecent, height, 0);
                break;
            case 2:
                localPosition = new Vector3(0, height, rightCorner.z * sidePrecent);
                break;
            case 3:
                localPosition = new Vector3(rightCorner.x * sidePrecent, height, rightCorner.z);
                break;
            case 4:
                localPosition = new Vector3(rightCorner.x, height, rightCorner.z * sidePrecent);
                break;
        }
        return localPosition + offset;
    }
}
