using UnityEngine;

[RequireComponent (typeof(SpawnPerimeter))]
public class SetPerimeterResolution : MonoBehaviour
{
    private SpawnPerimeter spawnPerimeter;
    public float y = 1;
    public float paddingUnits = 1;
    public new Camera camera;

    private void Start()
    {
        spawnPerimeter = GetComponent<SpawnPerimeter>();
        if(camera == null) {camera = Camera.main;}
        float x = 0;
        float y = 0;
        float width = Screen.width;
        float height = Screen.height;

        Vector3 leftBottomCorner = ScreenPointToWorldPoint(new Vector2(x,y));
        Vector3 rightUpCorner = ScreenPointToWorldPoint(new Vector2(width,height));

        spawnPerimeter.rectCornerLeftBottom.position = leftBottomCorner;
        spawnPerimeter.rectCornerRightUp.position = rightUpCorner;
    }

    private Vector3 ScreenPointToWorldPoint(Vector2 screenPoint)
    {
        Physics.Raycast(camera.ScreenPointToRay(screenPoint), out RaycastHit hit);
        return SetYPosition(hit.point);
    }


    private Vector3 SetYPosition(Vector3 screenPoint)
    {
        return new Vector3(screenPoint.x, y, screenPoint.z);
    }

}
