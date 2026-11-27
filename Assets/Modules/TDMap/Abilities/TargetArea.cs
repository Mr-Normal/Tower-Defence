using System.Collections.Generic;
using UnityEngine;

public class TargetArea : MonoBehaviour
{
    public Transform sphereCenter;

    public List<Vulnerable> GetVulnerable(float radius)
    {
        Collider[] colliders = Physics.OverlapSphere(sphereCenter.position, radius);
        List<Vulnerable> result = new List<Vulnerable>();
        Vulnerable vulnerable;
        foreach (Collider collider in colliders) {
            vulnerable = collider.GetComponent<Vulnerable>();
            if (vulnerable != null && !vulnerable.isDead)
            {
                result.Add(vulnerable);
            }
        }
        return result;
    }
}
