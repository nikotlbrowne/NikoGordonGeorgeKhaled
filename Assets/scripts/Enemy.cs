using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float health = 3;
    public bool dieNextFrame = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (dieNextFrame)
        {
            Die();
        }
    }
    public void TakeDamage(int damage)
    {
        Debug.Log("Enemy took " + damage + " damage!");
        health -= damage;
        if (health <= 0)
        {
            dieNextFrame = true;
        }
    }
    private void Die()
    {
        Debug.Log("Enemy died!");
        gameObject.SetActive(false);
    }
}
