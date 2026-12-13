

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.LowLevel;

public class playerMove : MonoBehaviour
{
    public float maxHealth = 100;
    public float health = 100;
    [SerializeField] private GameObject healthBar;
    private RectTransform healthBarRect;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D[] bc;
    private BoxCollider2D bc1;
    private BoxCollider2D bc2;
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public bool isGrounded = false;
    private Animator anim;
    private List<GameObject> attackableEnemies;
    public float knockbackTimer = 0f;
    private float damageCooldown = 0.5f;
    private float lastDamageTime = -1f;
    private bool isDashing = false;
    private float dashTimer = 0.6f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthBarRect = healthBar.GetComponent<RectTransform>();
        anim = transform.GetChild(0).gameObject.GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        bc = GetComponents<BoxCollider2D>();
        attackableEnemies = new List<GameObject>();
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
    public void TakeDamage(float damage)
    {
        if (Time.time - lastDamageTime < damageCooldown)
        {
            return; // Ignore damage if within cooldown period
        }
        float width = 1;
        float startingX = healthBarRect.localPosition.x;
        health -= damage;
        //health = Mathf.Clamp(health, 0, maxHealth);

        float healthPercentage = health / maxHealth;
        healthBarRect.localScale = new Vector3(width * healthPercentage, healthBarRect.localScale.y, healthBarRect.localScale.z);
        lastDamageTime = Time.time;
        if (health <= 0)
        {
            SceneManager.LoadScene("Die");
        }
    }

    private void Jump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2 (rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }
    private void Attack()
    {
        Debug.Log(attackableEnemies.Count);
        anim.SetTrigger("Attack");
        if (attackableEnemies.Count == 0)
        {
            return;
        }
        foreach (GameObject enemy in attackableEnemies)
        {
            if (enemy != null)
            {
                
                if (enemy.TryGetComponent<Enemy>(out Enemy component))
                {
                    component.TakeDamage(1);
                }
                if (enemy.TryGetComponent<Enemy2>(out Enemy2 component2))
                {
                    component2.TakeDamage(1);
                }
                
            }
        }
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Player collided with enemy");
            if (collision.isTrigger){
            return;
            }
            attackableEnemies.Add(collision.gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            attackableEnemies.Remove(collision.gameObject);
        }
    }
    private void dash()
    {
        rb.AddForce(new Vector2(rb.linearVelocity.normalized.x, 0.1f) * 18f, ForceMode2D.Impulse);
        rb.excludeLayers = LayerMask.GetMask("enemy");
        isDashing = true;
        dashTimer = 0.6f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.shiftKey.wasPressedThisFrame)
        {
            dash();
        }
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f) {
                
                isDashing = false;
                rb.excludeLayers = LayerMask.GetMask("default");
            }   
            return; // Exit early so we don't override the physics engine!
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame) {Jump();}
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Attack();
        }

        if (knockbackTimer > 0)
    {
        knockbackTimer -= Time.deltaTime;
        return; // Exit early so we don't override the physics engine!
    }
        Vector2 moveInput = Vector2.zero;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) {Jump();}
        //if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) {moveInput.y = -1f;}
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) {moveInput.x += -1f;}
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) {moveInput.x += 1f;}

        if (moveInput.magnitude > 1f)
        {
            moveInput.Normalize();
        }
        if (moveInput.x < 0f) {
            anim.SetBool("isPlaying", true);
            sr.flipX = true; 
            transform.GetChild(0).gameObject.transform.localPosition = new Vector2(-0.12f, 0f);
            bc1.offset = new Vector2(-0.04f, 0f);
            bc2.offset = new Vector2(-0.32f, 0f);
        }
        else if (moveInput.x > 0f) {
            anim.SetBool("isPlaying", true);
            sr.flipX = false; 
            transform.GetChild(0).gameObject.transform.localPosition = new Vector2(0.12f, 0f);
            bc1.offset = new Vector2(0.04f, 0f);
            bc2.offset = new Vector2(0.32f, 0f);
        } else{
            anim.SetBool("isPlaying", false);
        }
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        if (transform.position.y < -20f)
        {
            SceneManager.LoadScene("Die");
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        
         if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.isTrigger)
        {
            return;
        }
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.7f)
            {
                if (collision.gameObject.CompareTag("Ground")|| collision.gameObject.CompareTag("Enemy"))
                {
                    isGrounded = true;
                }
                break;
            }
        }
    }
}
