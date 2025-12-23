using UnityEngine;

public class Player_Script : MonoBehaviour
{
    [Header("Bileşenler")]
    public Player_HealthBar healthBar;
    public Animator animator;
    private Rigidbody2D rgb;
    private SpriteRenderer sr; 

    [Header("Hareket Ayarları")]
    public float speed = 5f; 
    public float jumpForce = 6f;
    float moveInput;
    
    [Header("Zemin Kontrolü")]
    public Transform groundCheck;
    public float radius = 0.2f;
    public LayerMask groundLayer;
    bool isGrounded;

    [Header("Saldırı Sistemi")]
    public Transform rightAttackPoint;
    public Transform leftAttackPoint;
    private Transform currentAttackPoint;

    public float attackRange = 0.5f; 
    public LayerMask enemyLayers;    
    public int attackDamage = 1;     

    bool died = false;

    // --- COMBO DEĞİŞKENLERİ ---
    private float holdTimer = 0f;
    private int clickCount = 0;
    private float comboResetTimer = 0f;
    private bool isHolding = false;

    // --- BLOCK DEĞİŞKENİ ---
    public bool isBlocking = false; 

    void Start()
    {
        sr = GetComponent<SpriteRenderer>(); 
        if(sr == null) sr = GetComponentInChildren<SpriteRenderer>();

        if(animator == null) animator = GetComponentInChildren<Animator>();
        rgb = GetComponent<Rigidbody2D>();

        if (healthBar == null) healthBar = FindFirstObjectByType<Player_HealthBar>();
        if(speed <= 0) speed = 5f;

        currentAttackPoint = rightAttackPoint;
    }

    void Update()
    {
        if (died) return;
        
        // --- 1. BLOCK (SAVUNMA) KONTROLÜ ---
        // Sağ Tık (1) basılıyken 'BlockIdle' moduna geç
        if (Input.GetMouseButton(1))
        {
            // Eğer savunmaya YENİ başlıyorsak (Tuşa bastığımız ilk kare)
            if (!isBlocking)
            {
                isBlocking = true;
                
                // --- İŞTE ÇÖZÜM BURASI ---
                // Kalkanı her kaldırdığımızda, geçmişten kalan "sarsılma" emrini iptal ediyoruz.
                // Böylece kalkanı açar açmaz sarsılmıyor.
                animator.ResetTrigger("blockHit"); 
                
                animator.SetBool("block", true); 
            }
            
            // Hareket etmesini engelle
            moveInput = 0; 
            rgb.linearVelocity = new Vector2(0, rgb.linearVelocity.y); 
            
            // Block yaparken diğer işlemleri yapmasın
            return; 
        }
        else
        {
            // Tuşu bıraktığı an block biter
            if(isBlocking)
            {
                isBlocking = false;
                animator.SetBool("block", false);
            }
        }

        // --- HAREKET KODLARI ---
        moveInput = Input.GetAxisRaw("Horizontal");
        
        if(moveInput != 0)
        {
            animator.SetBool("runn", true);
            if(moveInput > 0) 
            {
                sr.flipX = false; 
                currentAttackPoint = rightAttackPoint; 
            }
            else if(moveInput < 0) 
            {
                sr.flipX = true; 
                currentAttackPoint = leftAttackPoint; 
            }
        }
        else
        {
            animator.SetBool("runn", false);
        }

        // --- ZIPLAMA ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rgb.linearVelocity = new Vector2(rgb.linearVelocity.x, jumpForce);
            animator.SetTrigger("jump");
        }

        // --- SALDIRI SİSTEMİ ---
        HandleAttackInput();

        // --- DİĞER ---
        if (Input.GetKeyDown(KeyCode.Z)) animator.SetTrigger("roll");
        if (Input.GetKey(KeyCode.LeftShift)) speed = 8f; else speed = 5f;

        // --- ÖLÜM ---
        if (healthBar != null && healthBar.isDead && !died)
        {
            died = true;
            animator.SetTrigger("deathT");
            rgb.simulated = false; 
            this.enabled = false;  
        }
    }

    void HandleAttackInput()
    {
        if (Input.GetMouseButtonDown(0)) { holdTimer = 0f; isHolding = true; }
        if (Input.GetMouseButton(0))
        {
            holdTimer += Time.deltaTime;
            if (holdTimer > 0.4f && isHolding)
            {
                animator.SetTrigger("attack3");
                Attack();
                isHolding = false; 
                clickCount = 0;    
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            if (holdTimer <= 0.4f)
            {
                clickCount++; 
                comboResetTimer = 1f; 

                if (clickCount == 1) { animator.SetTrigger("attack1"); Attack(); }
                else if (clickCount >= 2) { animator.SetTrigger("attack2"); Attack(); clickCount = 0; }
            }
            isHolding = false;
        }
        if (comboResetTimer > 0) { comboResetTimer -= Time.deltaTime; if (comboResetTimer <= 0) clickCount = 0; }
    }

    void FixedUpdate()
    {
        // Block yaparken fiziksel olarak itilmesin
        if(!died && !isBlocking) 
            rgb.linearVelocity = new Vector2(moveInput * speed, rgb.linearVelocity.y);
            
        if(groundCheck != null) isGrounded = Physics2D.OverlapCircle(groundCheck.position, radius, groundLayer);
    }

    void Attack()
    {
        if (currentAttackPoint == null) return;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(currentAttackPoint.position, attackRange, enemyLayers);
        foreach(Collider2D enemy in hitEnemies)
        {
            goblinyapayzeka goblin = enemy.GetComponent<goblinyapayzeka>();
            if(goblin != null) goblin.TakeDamage(attackDamage);
            skeletonyapayzeka skeleton = enemy.GetComponent<skeletonyapayzeka>();
            if(skeleton != null) skeleton.TakeDamage(attackDamage);
        }
    }

    // --- HASAR YEME (NORMAL) ---
    public void TriggerHurt()
    {
        if (died || isBlocking) return; 
        animator.SetTrigger("hurt");
    }

    // --- BLOCK VURUŞU (IMPACT) ---
    public void TriggerBlockHit()
    {
        if (died) return;
        animator.SetTrigger("blockHit");
    }

    void OnDrawGizmosSelected()
    {
        if (rightAttackPoint != null) { Gizmos.color = Color.blue; Gizmos.DrawWireSphere(rightAttackPoint.position, attackRange); }
        if (leftAttackPoint != null) { Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(leftAttackPoint.position, attackRange); }
    }
}