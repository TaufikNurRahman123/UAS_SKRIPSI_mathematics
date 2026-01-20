using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float sprintSpeed; // Speed when sprinting
    public float speed; // Current speed
    public float jumpingPower;
    public float wallCheckDistance;

    public bool canSprint = true; // Boolean to control whether the player can sprint or not

    private float defaultSpeed; // Default speed
    private float horizontal;
    private float horizontal2;
    private bool isFacingRight = true;

    private bool isSprinting; // Added variable to track sprinting state

    private int jumpsRemaining; // Number of jumps remaining

    [Header("Components")]
    private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private LayerMask wallLayer;
    AudioSource footstepAudioSource;
    [SerializeField] private AudioClip[] footstepSounds; // Array of footstep sounds
    [SerializeField] FixedJoystick joystick;

    [Header("Script Reference")]
    private PlayerController playerController;
    private PlayerStatus playerStatus;

    [Header("Audio Clip")]
    public AudioClip jumpSound;
    public AudioClip landingSound;

    private Animator anim;
    private bool isPlayingFootstep;

    void Awake()
    {
        playerStatus = GetComponent<PlayerStatus>();
        playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        defaultSpeed = speed;
        jumpsRemaining = 2;

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        footstepAudioSource = GetComponent<AudioSource>();
        isPlayingFootstep = false;
    }

    private void Update()
    {
        horizontal = joystick.Horizontal;

        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }

        // Sprinting logic
        if (Input.GetKeyDown(KeyCode.LeftShift) && canSprint)
        {
            isSprinting = true;
            speed = sprintSpeed;
        }

        if (Input.GetKeyUp(KeyCode.LeftShift) || !canSprint)
        {
            isSprinting = false;
            speed = defaultSpeed;
        }

        // Optional: kirim ke animator biar bisa bikin animasi lari cepat
        anim.SetBool("isSprinting", isSprinting);

        // Footstep sound
        if ((Mathf.Abs(horizontal) > 0 || Mathf.Abs(horizontal2) > 0) && IsGrounded() && !isPlayingFootstep)
        {
            StartCoroutine(PlayFootstepSound());
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);

        anim.SetFloat("xVelocity", Mathf.Abs(rb.velocity.x));
        anim.SetBool("isGrounded", IsGrounded());
        anim.SetBool("isMoving", Mathf.Abs(horizontal) > 0);

        if (IsFacingWall())
        {
            anim.SetFloat("xVelocity", 0f);
        }

        Flip();
    }

    public void Jump()
    {
        if (IsGrounded())
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpingPower);
            jumpsRemaining = 1;
            anim.SetTrigger("jump");
            AudioManager.instance.PlaySound(jumpSound);
        }
        else if (jumpsRemaining > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpingPower);
            jumpsRemaining--;
            anim.SetTrigger("jump");
            AudioManager.instance.PlaySound(jumpSound);
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.01f, groundLayer);
    }

    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    private bool IsFacingWall()
    {
        float direction = isFacingRight ? 1f : -1f;
        Vector2 rayOrigin = new Vector2(wallCheck.position.x, wallCheck.position.y);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.right * direction, wallCheckDistance, wallLayer);
        return hit.collider != null;
    }

    private IEnumerator PlayFootstepSound()
    {
        isPlayingFootstep = true;
        while (Mathf.Abs(rb.velocity.x) > 0 && IsGrounded())
        {
            AudioClip footstep = footstepSounds[Random.Range(0, footstepSounds.Length)];
            AudioManager.instance.PlaySound(footstep);
            yield return new WaitForSeconds(footstep.length);
        }
        isPlayingFootstep = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            AudioManager.instance.PlaySound(landingSound);
        }

        if (collision.gameObject.CompareTag("Water"))
        {
            Die();
        }
    }

    public void Die()
    {
        anim.SetBool("die", true);
        enabled = false; // disable this script

        if (playerStatus != null)
        {
            // Panggil method publik dari PlayerStatus untuk mengurangi HP jadi 0
            playerStatus.TakeDamage(playerStatus.currHealth);
        }
        else
        {
            Debug.LogWarning("PlayerStatus not found on Player!");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            Die();
        }
    }
}
