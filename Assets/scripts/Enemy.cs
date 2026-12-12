using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float health = 3;
    public bool dieNextFrame = false;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private GameObject player;
    private BoxCollider2D[] bc;
    private BoxCollider2D bc1;
    private BoxCollider2D bc2;
    private Transform pt;
    private float nextAttackTime = 0f;
    public float damageCooldown = 1f;
    private Vector2 knockbackDir = Vector2.zero;
    [SerializeField] private float knockbackForce = 1f;
    [SerializeField] private float upwardModifier = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bc = GetComponents<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        sr = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player");
        pt = player.transform;
        foreach (BoxCollider2D boxCollider2D in bc)
        {
            if (boxCollider2D.isTrigger == false)
            {
                bc1 = boxCollider2D;
                break;
            }
        }
        foreach (BoxCollider2D boxCollider2D in bc)
        {
            if (boxCollider2D.isTrigger == true)
            {
                bc2 = boxCollider2D;
                break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (dieNextFrame)
        {
            Die();
        }
        if (rb.linearVelocity.x < 0f) {
            //anim.SetBool("isPlaying", true);
            //transform.GetChild(0).gameObject.transform.localPosition = new Vector2(-0.12f, 0f);
            //bc1.offset = new Vector2(-0.04f, 0f);
        }
        else if (rb.linearVelocity.x > 0f) {
            //anim.SetBool("isPlaying", true);
            //transform.GetChild(0).gameObject.transform.localPosition = new Vector2(0.12f, 0f);
            //bc1.offset = new Vector2(0.04f, 0f);
        } else{
            //anim.SetBool("isPlaying", false);
        }
    }
    private void FixedUpdate()
    {
        Vector2 distCheck = (Vector2)pt.position - (Vector2)transform.position;
        if(distCheck.sqrMagnitude < 100)
        {
            if (distCheck.x < 0)
            {
                transform.position = new Vector2(transform.position.x + -0.1f, transform.position.y);
                sr.flipX = false; 
                bc2.offset = new Vector2(-1f, 0f);
                knockbackDir = new Vector2(-1f, 0f);
            }
            else if (distCheck.x > 0)
            {
                transform.position = new Vector2(transform.position.x + 0.1f, transform.position.y);
                sr.flipX = true; 
                bc2.offset = new Vector2(1f, 0f);
                knockbackDir = new Vector2(1f, 0f);
            }
            if (transform.position.y < -20f)
            {
            Destroy(gameObject);
            }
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
    private void OnTriggerStay2D(Collider2D other)
    {
        Debug.Log("player in range");
        if (other.isTrigger){
            return;
            }
        // 1. Check if the object we hit has the correct tag
        if (other.CompareTag("Player"))
        {   
             if (Time.time >= nextAttackTime)
            {
            // 2. Look for the health or damage component on that target
            if (other.gameObject.TryGetComponent<Rigidbody2D>(out Rigidbody2D targetRb))
            {
            // 1. Get the direction the attacker is facing

            // 2. Optional: Zero out the Y axis so they fly flat, then add a controlled lift
            knockbackDir.y = upwardModifier;

            // 3. Apply the force
            targetRb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
            }
            if (other.gameObject.TryGetComponent<playerMove>(out playerMove targetPlayerController))
            {
                targetPlayerController.knockbackTimer = 0.5f;
              
                
                targetPlayerController.TakeDamage(1);
                Debug.Log("hit");

                
                nextAttackTime = Time.time + damageCooldown;
            }
            }
        }
    }
}
