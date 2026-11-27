using UnityEngine;
using UnityEngine.Events;

public class Vulnerable: MonoBehaviour
{
    public LiveSettings settings;
    public int hp = 10;
    public int maxhp = 10;
    public UnityEvent onDie;
    public UnityEvent onTakeDamage;
    public bool isDead = false;
    
    private void Awake()
    {
        hp = settings.maxHP;
        maxhp = settings.maxHP;
    }

    public void TakeDamage(int damage)
    {
        if(isDead) return;
        onTakeDamage.Invoke();
        hp -= damage;
        if(hp <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (!isDead)
        {
            hp = 0;
            isDead = true;
            onDie.Invoke();
            Destroy(gameObject, settings.secondsToClearDeadBody);
        }
    }
}
