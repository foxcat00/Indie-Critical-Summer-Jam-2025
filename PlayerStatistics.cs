using UnityEngine;

public class PlayerStatistics : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = startingHealth;
        inventory = GetComponent<PlayerInventory>();
    }

    float startingHealth  = 100f;
    public float currentHealth;
    public float attackDamage()
    {
        float damage = 2f;
        if(inventory.GetValue("Axe"))
        {
            damage += 2f;
        }
        return damage;
    }
    public PlayerInventory inventory;

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
    }
}
