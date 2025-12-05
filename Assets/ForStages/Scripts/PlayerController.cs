using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 5.0f;
    [SerializeField] private float jumpForce = 5.0f;
    [SerializeField] private AudioSource pickUpSound;
    
    private Animator playerAnimator;
    private Rigidbody2D rb2D;
    private SpriteRenderer spriteRenderer;
    private AudioSource jumpSound;
    private bool isGrounded;
    private float movementX;
    private readonly string[] GroundTags = { "Ground", "Platform" };

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        jumpSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        movementX = Input.GetAxisRaw("Horizontal");

        FlipPlayer();

        playerAnimator.SetFloat("Speed", Mathf.Abs(movementX));
        
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) 
        {
            rb2D.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            jumpSound.Play();
            isGrounded = false;
            playerAnimator.SetBool("IsJumping", !isGrounded);
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Main Menu");
        }
    }

    void FixedUpdate()
    {
        rb2D.velocity = new Vector2(movementX * playerSpeed, rb2D.velocity.y);
    }

    private void FlipPlayer()
    {
        if (movementX < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (movementX > 0) 
        {
            spriteRenderer.flipX = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Finish"))
        {
            int levelsCompleted = PlayerPrefs.GetInt("Level Completed", 0);
            int currentLevel = SceneManager.GetActiveScene().buildIndex;
            if (currentLevel > levelsCompleted)
            {
                PlayerPrefs.SetInt("Level Completed", currentLevel);
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else if (collision.CompareTag("Enemy"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else if (collision.CompareTag("Gem"))
        {
            Destroy(collision.gameObject);
            pickUpSound.Play();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        foreach (string tag in GroundTags)
        {
            if (collision.collider.CompareTag(tag))
            {
                isGrounded = true;
                playerAnimator.SetBool("IsJumping", !isGrounded);
            }
        }
    }
}
