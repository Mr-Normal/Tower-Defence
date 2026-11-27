using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShowCastleHP : MonoBehaviour
{
    [SerializeField] private Vulnerable vulnerable;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text hp;
    [SerializeField] private TMP_Text hpMax;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Refresh();
    }

    // Update is called once per frame
    void Update()
    {
        Refresh();
    }

    void Refresh()
    {
        slider.value = (float)HP / HPMax;
        hp.text = HP.ToString();
        hpMax.text = HPMax.ToString();
    }
    
    private int HP
    {
        get { return vulnerable.hp; }
    }

    private int HPMax
    {
        get { return vulnerable.maxhp; }
    }

}
