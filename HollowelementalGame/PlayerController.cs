using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float jumpForce = 16f;
    public float dashForce = 20f;
    public float dashDuration = 0.2f;
    public float wallSlideSpeed = 3f;
    public float wallJumpForce = 12f;
    
    [Header("Ground Check")]
    public Transform groundCheck;
    public Transform wallCheck;
    public LayerMask groundLayer;
    public float checkRadius = 0.2f;
    
    [Header("Abilities")]
    public bool canDoubleJump = false;
    public bool canWallJump = false;
    public bool canDash = false;
    
    [Header("Combat")]
    public int maxHealth = 100;
    public int currentHealth;
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;
    public int attackDamage = 20;
    
    // Private variables
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    
    private float horizontalInput;
    private bool isGrounded;
    private bool isWallSliding;
    private bool facingRight = true;
    
    private bool isDashing = false;
    private float dashTime;
    private float dashCooldown = 1f;
    private float lastDashTime;
    
    private bool hasDoubleJumped = false;
    private bool canAttack = true;
    private float attackCooldown = 0.5f;
    private float lastAttackTime;
    
    // Input handling
    private bool jumpPressed;
    private bool dashPressed;
    private bool attackPressed;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        currentHealth = maxHealth;
        
        // Create ground check if not assigned
        if (groundCheck == null)
        {
            groundCheck = new GameObject("GroundCheck").transform;
            groundCheck.SetParent(transform);
            groundCheck.localPosition = new Vector3(0, -0.5f, 0);
        }
        
        // Create wall check if not assigned
        if (wallCheck == null)
        {
            wallCheck = new GameObject("WallCheck").transform;
            wallCheck.SetParent(transform);
            wallCheck.localPosition = new Vector3(0.5f, 0, 0);
        }
        
        // Create attack point if not assigned
        if (attackPoint == null)
        {
            attackPoint = new GameObject("AttackPoint").transform;
            attackPoint.SetParent(transform);
            attackPoint.localPosition = new Vector3(0.8f, 0, 0);
        }
    }
    
    void Update()
    {
        GetInput();
        CheckGrounded();
        CheckWallSliding();
        HandleMovement();
        HandleJumping();
        HandleDashing();
        HandleCombat();
        UpdateAnimations();
    }
    
    void GetInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W);
        dashPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.E);
        attackPressed = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.X);
    }
    
    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        
        if (isGrounded)
        {
            hasDoubleJumped = false;
        }
    }
    
    void CheckWallSliding()
    {
        if (canWallJump)
        {
            isWallSliding = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer) 
                           && !isGrounded && rb.velocity.y < 0;
        }
    }
    
    void HandleMovement()
    {
        if (!isDashing)
        {
            rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);
            
            // Handle wall sliding
            if (isWallSliding)
            {
                rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -wallSlideSpeed, float.MaxValue));
            }
        }
        
        // Flip sprite based on movement direction
        if (horizontalInput > 0 && !facingRight)
            Flip();
        else if (horizontalInput < 0 && facingRight)
            Flip();
    }
    
    void HandleJumping()
    {
        if (jumpPressed)
        {
            if (isGrounded)
            {
                // Normal jump
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
            else if (isWallSliding && canWallJump)
            {
                // Wall jump
                rb.velocity = new Vector2(-horizontalInput * wallJumpForce, jumpForce);
            }
            else if (!hasDoubleJumped && canDoubleJump)
            {
                // Double jump
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                hasDoubleJumped = true;
            }
        }
    }
    
    void HandleDashing()
    {
        if (canDash && dashPressed && Time.time >= lastDashTime + dashCooldown && !isDashing)
        {
            StartDash();
        }
        
        if (isDashing)
        {
            dashTime -= Time.deltaTime;
            if (dashTime <= 0)
            {
                EndDash();
            }
        }
    }
    
    void StartDash()
    {
        isDashing = true;
        dashTime = dashDuration;
        lastDashTime = Time.time;
        
        Vector2 dashDirection = new Vector2(facingRight ? 1 : -1, 0);
        rb.velocity = dashDirection * dashForce;
        
        // Add dash effect here
        CreateDashEffect();
    }
    
    void EndDash()
    {
        isDashing = false;
        rb.velocity = new Vector2(rb.velocity.x * 0.5f, rb.velocity.y);
    }
    
    void HandleCombat()
    {
        if (attackPressed && canAttack && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack();
        }
    }
    
    void Attack()
    {
        canAttack = false;
        lastAttackTime = Time.time;
        
        // Play attack animation
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }
        
        // Detect enemies in range
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        
        foreach (Collider2D enemy in hitEnemies)
        {
            // Deal damage to enemy
            var enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }
        
        // Reset attack after cooldown
        Invoke("ResetAttack", attackCooldown);
    }
    
    void ResetAttack()
    {
        canAttack = true;
    }
    
    void Flip()
    {
        facingRight = !facingRight;
        spriteRenderer.flipX = !facingRight;
        
        // Flip wall check and attack point positions
        Vector3 wallCheckPos = wallCheck.localPosition;
        wallCheckPos.x *= -1;
        wallCheck.localPosition = wallCheckPos;
        
        Vector3 attackPos = attackPoint.localPosition;
        attackPos.x *= -1;
        attackPoint.localPosition = attackPos;
    }
    
    void UpdateAnimations()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsWallSliding", isWallSliding);
            animator.SetBool("IsDashing", isDashing);
            animator.SetFloat("VelocityY", rb.velocity.y);
        }
    }
    
    void CreateDashEffect()
    {
        // Create particle effect or visual feedback for dash
        // This will be implemented when we add particle systems
    }
    
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Play hurt animation/effect
            StartCoroutine(HurtEffect());
        }
    }
    
    void Die()
    {
        // Handle player death
        Debug.Log("Player died!");
        // Respawn or game over logic
    }
    
    System.Collections.IEnumerator HurtEffect()
    {
        // Flash red or other hurt effect
        spriteRenderer.color = Color.red;
        yield return new UnityEngine.WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }
    
    // Method to unlock abilities (called by progression system)
    public void UnlockAbility(string abilityName)
    {
        switch (abilityName.ToLower())
        {
            case "doublejump":
                canDoubleJump = true;
                break;
            case "walljump":
                canWallJump = true;
                break;
            case "dash":
                canDash = true;
                break;
        }
    }
    
    // Visualize attack range and checks in editor
    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
        
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
        
        if (wallCheck != null)
        {
            Gizmos.color = isWallSliding ? Color.blue : Color.white;
            Gizmos.DrawWireSphere(wallCheck.position, checkRadius);
        }
    }
}
