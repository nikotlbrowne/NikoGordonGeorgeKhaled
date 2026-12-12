using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float spinSpeed = 100f;
    public float lifetime = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        lifetime -= Time.deltaTime;
        if (lifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }
    void FixedUpdate()
    {
        transform.GetChild(0).Rotate(transform.forward * spinSpeed * Time.fixedDeltaTime);
        transform.Translate(transform.right * speed * Time.fixedDeltaTime);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Bullet hit: " + collision.gameObject.name);
        if (!collision.isTrigger){
            if (collision.gameObject.CompareTag("Player"))
            {
                collision.gameObject.GetComponent<playerMove>().TakeDamage(1);
            }
            Destroy(gameObject);
        }
     }
}

