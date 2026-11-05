using UnityEngine;

public class HealthScript : MonoBehaviour
{
    [SerializeField] private float health = 100f;

    private float maxHealth;

    void Start()
    {
        maxHealth = health;
    }

    public void ReduceHealth(int damage)
    {
        if(damage >= health)
        {
            health = 0;
        }
        else
        {
            health -= damage;
        }
    }

    public void AddHealth(int cure)
    {
        if((cure+health) >= maxHealth)
        {
            health = maxHealth;
        }
        else
        {
            health += cure;
        }
    }
}
