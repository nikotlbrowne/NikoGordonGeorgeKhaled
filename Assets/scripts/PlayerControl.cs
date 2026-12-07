

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class playerMove : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D[] bc;
    private BoxCollider2D bc1;
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public bool isGrounded = false;
    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = transform.GetChild(0).gameObject.GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        bc = GetComponents<BoxCollider2D>();
        foreach (BoxCollider2D boxCollider2D in bc)
        {
            if (boxCollider2D.isTrigger == false)
            {
                bc1 = boxCollider2D;
                break;
            }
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

    // Update is called once per frame
    void Update()
    {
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
        }
        else if (moveInput.x > 0f) {
            anim.SetBool("isPlaying", true);
            sr.flipX = false; 
            transform.GetChild(0).gameObject.transform.localPosition = new Vector2(0.12f, 0f);
            bc1.offset = new Vector2(0.04f, 0f);
        } else{
            anim.SetBool("isPlaying", false);
        }
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.7f)
            {
                isGrounded = true;
                break;
            }
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.7f)
            {
                isGrounded = false;
                break;
            }
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
