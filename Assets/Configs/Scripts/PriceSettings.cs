using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Price", menuName = "Scriptable Objects/Price")]
public class PriceSettings : ScriptableObject
{
    public int price;
}
