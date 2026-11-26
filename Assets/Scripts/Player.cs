using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 6f;
    public float jumpForce = 20f;

    [Header("Health")]
    public int maxHealth = 10;

    [Header("Jump Physics")]
    public float fallMultiplier = 2.8f;
    public float lowJumpMultiplier = 2f;

    [Header("Knockback")]
    public float knockbackForce = 10f;
    public float knockbackDuration = 0.2f;

    [Header("Slide")]
    public float slideSpeed = 12f;
    public float slideDuration = 0.5f;

    [Header("Collider")]
    public Vector2 slideColliderSize =
        new Vector2(1f, 0.5f);

    public Vector2 slideColliderOffset =
        new Vector2(0f, -0.25f);

    [Header("Combat")]
    public Vector2 attackSize =
        new Vector2(1.5f, 1f);

    public Vector2 attackOffset =
        new Vector2(1f, 0f);

    public LayerMask enemyLayer;

    [Header("Gun")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    public int maxBullets = 6;

    public float reloadTime = 2f;

    [Header("Gun Animation")]
    public float gunHoldTime = 0.7f;

    [Header("Gun Timing")]
    public float firstShotDelay = 0.18f;

    public float rapidShotCooldown = 0.1f;

    public float meleeDamage = 1f;

    [Header("Ground Check")]
    public Transform groundCheck;

    public Vector2 groundCheckSize =
        new Vector2(1f, 0.2f);

    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private PlayerControls controls;
    private BoxCollider2D boxCollider;

    private Vector2 movement;

    private bool isGrounded;
    private bool wasGrounded;

    private bool facingRight = true;

    private bool isSliding;
    private bool isAttacking;
    private bool isDead;
    private bool isHurt;


    private bool isReloading;
    private bool canShoot = true;

    // PISTOLA
    private bool gunEquipped = false;

    private int currentHealth;
    private int currentBullets;

    private Coroutine resetGunCoroutine;
    private Coroutine gunCoroutine;

    private Vector2 originalColliderSize;
    private Vector2 originalColliderOffset;

    // =================================
    // AWAKE
    // =================================

    void Awake()
    {
        controls = new PlayerControls();

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();

        controls.Player.Move.performed += ctx =>
            movement = ctx.ReadValue<Vector2>();

        controls.Player.Move.canceled += ctx =>
            movement = Vector2.zero;

        controls.Player.Jump.performed += ctx =>
            Jump();

        controls.Player.Slide.started += ctx =>
            Slide();

        controls.Player.Attack1.started += ctx =>
            Attack1();

        controls.Player.Attack2.started += ctx =>
            Attack2();
    }

    void OnEnable()
    {
        if (controls != null)
            controls.Enable();
    }

    void OnDisable()
    {
        if (controls != null)
            controls.Disable();
    }

    // =================================
    // START
    // =================================

    void Start()
    {
        currentHealth = maxHealth;

        currentBullets = maxBullets;

        originalColliderSize =
            boxCollider.size;

        originalColliderOffset =
            boxCollider.offset;

        rb.gravityScale = 4f;

        rb.freezeRotation = true;

        rb.collisionDetectionMode =
            CollisionDetectionMode2D.Continuous;

        rb.interpolation =
            RigidbodyInterpolation2D.Interpolate;

        // Actualiza la UI al arrancar por si acaso
        if (GameManager.Instance != null) GameManager.Instance.ActualizarUI();
    }

    // =================================
    // UPDATE
    // =================================

    void Update()
    {
        if (isDead)
            return;

        CheckGround();

        HandleLanding();

        BetterJump();

        Flip();

        // CANCELA ANIMACIÓN GUN
        // SI EL JUGADOR CAMINA
        HandleGunMovementCancel();

        UpdateAnimations();
    }

    // =================================
    // FIXED UPDATE
    // =================================

    void FixedUpdate()
    {
        if (
            isSliding ||
            isAttacking ||
            isDead ||
            isHurt
        )
            return;

        rb.linearVelocity =
            new Vector2(
                movement.x * speed,
                rb.linearVelocity.y
            );
    }

    // =================================
    // GROUND CHECK
    // =================================

    void CheckGround()
    {
        wasGrounded = isGrounded;

        isGrounded = Physics2D.OverlapBox(
            groundCheck.position,
            groundCheckSize,
            0f,
            groundLayer
        );
    }

    // =================================
    // LANDING
    // =================================

    void HandleLanding()
    {
        if (
            !wasGrounded &&
            isGrounded &&
            rb.linearVelocity.y <= 0
        )
        {
            anim.ResetTrigger("JumpTrigger");
            anim.SetTrigger("Land");
        }
    }

    // =================================
    // BETTER JUMP
    // =================================

    void BetterJump()
    {
        // CAIDA
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity +=
                Vector2.up *
                Physics2D.gravity.y *
                (fallMultiplier - 1) *
                Time.deltaTime;
        }

        // SALTO CORTO
        else if (
            rb.linearVelocity.y > 0 &&
            !Keyboard.current.spaceKey.isPressed
        )
        {
            rb.linearVelocity +=
                Vector2.up *
                Physics2D.gravity.y *
                (lowJumpMultiplier - 1) *
                Time.deltaTime;
        }
    }

    // =================================
    // JUMP
    // =================================

    void Jump()
    {
        if (
            !isGrounded ||
            isSliding ||
            isAttacking ||
            isDead
        )
            return;

        isGrounded = false;

        rb.linearVelocity =
            new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

        anim.ResetTrigger("Land");
        anim.SetTrigger("JumpTrigger");
    }

    // =================================
    // FLIP
    // =================================

    void Flip()
    {
        if (movement.x > 0 && !facingRight)
        {
            facingRight = true;

            transform.rotation =
                Quaternion.Euler(0, 0, 0);
        }
        else if (
            movement.x < 0 &&
            facingRight
        )
        {
            facingRight = false;

            transform.rotation =
                Quaternion.Euler(0, 180, 0);
        }
    }

    // =================================
    // SLIDE
    // =================================

    void Slide()
    {
        // NO HACER SLIDE EN EL AIRE
        if (!isGrounded)
            return;

        if (
            isSliding ||
            isDead
        )
            return;

        StartCoroutine(
            SlideCoroutine()
        );
    }

    IEnumerator SlideCoroutine()
    {
        isSliding = true;

        // =================================
        // ANIMACIÓN SLIDE
        // =================================

        anim.ResetTrigger("Slide");
        anim.SetTrigger("Slide");

        Vector2 slideDir =
            transform.right;

        float timer = 0f;

        // =================================
        // IMPULSO MÁS LARGO
        // =================================

        while (
            timer < slideDuration + 0.10f
        )
        {
            rb.linearVelocity =
                new Vector2(
                    slideDir.x * (slideSpeed + 2f),
                    rb.linearVelocity.y
                );

            timer += Time.deltaTime;

            yield return null;
        }

        isSliding = false;
    }
    // =================================
    // ATAQUE ESPADA
    // =================================

    void Attack1()
    {
        // =================================
        // EVITAR SPAM ATAQUE
        // =================================

        if (
            isAttacking ||
            isDead
        )
            return;

        StartCoroutine(
            AttackCoroutine()
        );
    }

    IEnumerator AttackCoroutine()
    {
        isAttacking = true;

        // =================================
        // CANCELAR SLIDE AL ATACAR
        // =================================

        isSliding = false;

        // =================================
        // ATAQUE EN SUELO
        // =================================

        if (isGrounded)
        {
            // =============================
            // DETENER MOVIMIENTO SOLO
            // EN ATAQUE TERRESTRE
            // =============================

            rb.linearVelocity =
                new Vector2(
                    0f,
                    rb.linearVelocity.y
                );

            anim.ResetTrigger("AttackAir");
            anim.ResetTrigger("Attack1");

            anim.SetTrigger("Attack1");
        }

        // =================================
        // ATAQUE EN AIRE
        // =================================

        else
        {
            anim.ResetTrigger("Attack1");
            anim.ResetTrigger("AttackAir");

            anim.SetTrigger("AttackAir");
        }

        // =================================
        // PEQUEÑO DELAY
        // =================================

        yield return new WaitForSeconds(
            0.01f
        );

        // =================================
        // MANTENER QUIETO SOLO EN PISO
        // =================================

        if (isGrounded)
        {
            float attackTimer = 0f;

            while (attackTimer < 0.20f)
            {
                rb.linearVelocity =
                    new Vector2(
                        0f,
                        rb.linearVelocity.y
                    );

                attackTimer += Time.deltaTime;

                yield return null;
            }
        }

        // =================================
        // POSICIÓN DEL ATAQUE
        // =================================

        Vector2 attackPosition =
            (Vector2)transform.position +
            (Vector2)(
                transform.right *
                (attackOffset.x + 0.5f)
            ) +
            new Vector2(
                0,
                attackOffset.y
            );

        // =================================
        // TAMAÑO DEL GOLPE
        // =================================

        Vector2 finalAttackSize =
            new Vector2(
                attackSize.x + 0.7f,
                attackSize.y + 0.3f
            );

        // =================================
        // DETECTAR ENEMIGOS
        // =================================

        Collider2D[] hits =
            Physics2D.OverlapBoxAll(
                attackPosition,
                finalAttackSize,
                0f,
                enemyLayer
            );

        Debug.Log(
            "Enemigos golpeados: " +
            hits.Length
        );

        foreach (Collider2D hit in hits)
        {
            Debug.Log(
                "Golpeaste enemigo: " +
                hit.name
            );

            EnemyPatrol enemy =
                hit.GetComponent<EnemyPatrol>();

            if (enemy != null)
            {
                Debug.Log(
                    "Daño realizado: " +
                    meleeDamage
                );

                enemy.TakeDamage(
                    meleeDamage
                );
            }
        }

        // =================================
        // ESPERAR FIN DE ANIMACIÓN
        // =================================

        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
       

        float attackDuration =
            stateInfo.length;

        yield return new WaitForSeconds(
            attackDuration
        );

        // =================================
        // DESBLOQUEAR ATAQUE
        // =================================

        isAttacking = false;
    }
    // =================================
    // ATAQUE PISTOLA
    // =================================

    void Attack2()
    {
        // =================================
        // CANCELAR SLIDE AL DISPARAR
        // =================================

        if (isSliding)
        {
            isSliding = false;
        }

        // NO DISPARAR CAMINANDO
        if (
            Mathf.Abs(movement.x) > 0.1f
        )
            return;

        if (
            isDead ||
            isReloading ||
            !canShoot ||
            !isGrounded
        )
            return;

        if (currentBullets <= 0)
        {
            StartCoroutine(
                ReloadGun()
            );

            return;
        }

        if (gunCoroutine != null)
        {
            StopCoroutine(
                gunCoroutine
            );
        }

        gunCoroutine =
            StartCoroutine(
                GunCoroutine()
            );
    }

    IEnumerator GunCoroutine()
    {
        canShoot = false;

        currentBullets--;

        if (resetGunCoroutine != null)
        {
            StopCoroutine(
                resetGunCoroutine
            );
        }

        // PRIMER DISPARO
        if (!gunEquipped)
        {
            gunEquipped = true;

            anim.ResetTrigger("Attack2");
            anim.SetTrigger("Attack2");

            yield return new WaitForSeconds(
                firstShotDelay
            );

            ShootProjectile();
        }

        // DISPAROS RÁPIDOS
        else
        {
            anim.ResetTrigger("Attack2");
            anim.SetTrigger("Attack2");

            ShootProjectile();

            yield return new WaitForSeconds(
                rapidShotCooldown
            );
        }

        resetGunCoroutine =
            StartCoroutine(
                ResetGunAnimation()
            );

        canShoot = true;

        if (currentBullets <= 0)
        {
            StartCoroutine(
                ReloadGun()
            );
        }
    }

    void ShootProjectile()
    {
        if (
            firePoint != null &&
            projectilePrefab != null
        )
        {
            GameObject projectile =
                Instantiate(
                    projectilePrefab,
                    firePoint.position,
                    Quaternion.identity
                );

            Projectile proj =
                projectile.GetComponent<Projectile>();

            if (proj != null)
            {
                proj.SetDirection(
                    transform.right
                );
            }
        }
    }

    IEnumerator ResetGunAnimation()
    {
        yield return new WaitForSeconds(
            gunHoldTime
        );

        gunEquipped = false;

        anim.ResetTrigger("Attack2");
    }

    IEnumerator ReloadGun()
    {
        isReloading = true;

        gunEquipped = false;

        anim.ResetTrigger("Attack2");

        yield return new WaitForSeconds(
            reloadTime
        );

        currentBullets = maxBullets;

        isReloading = false;
    }

    // =================================
    // CANCELAR POSE PISTOLA
    // =================================

    void HandleGunMovementCancel()
    {
        if (
            gunEquipped &&
            Mathf.Abs(movement.x) > 0.1f
        )
        {
            gunEquipped = false;

            anim.ResetTrigger("Attack2");

            if (resetGunCoroutine != null)
            {
                StopCoroutine(
                    resetGunCoroutine
                );
            }
        }
    }

    // =================================
    // DAÑO
    // =================================

    public void TakeDamage(
        int damage,
        Vector2 enemyPosition
    )
    {
        if (
            isDead ||
            isHurt
        )
            return;

        currentHealth -= damage;

        // AVISO AL GAMEMANAGER: Nuestra vida cambió, actualiza el texto
        if (GameManager.Instance != null) GameManager.Instance.ActualizarUI();

        anim.SetTrigger("Hurt");

        StartCoroutine(
            Knockback(enemyPosition)
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator Knockback(
        Vector2 enemyPosition
    )
    {
        isHurt = true;

        // Asegurarse de mantener la velocidad lineal en cero antes de añadir fuerza
        rb.linearVelocity = Vector2.zero;

        Vector2 direction =
            (
                transform.position -
                (Vector3)enemyPosition
            ).normalized;

        rb.AddForce(
            new Vector2(
                direction.x *
                knockbackForce,
                5f
            ),
            ForceMode2D.Impulse
        );

        yield return new WaitForSeconds(
            knockbackDuration
        );

        isHurt = false;
    }

    // =================================
    // MUERTE
    // =================================

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        rb.linearVelocity =
            Vector2.zero;

        anim.SetTrigger("Die");

        StartCoroutine(
            RestartLevel()
        );
    }

    IEnumerator RestartLevel()
    {
        yield return new WaitForSeconds(
            2f
        );

        SceneManager.LoadScene(
            SceneManager
            .GetActiveScene()
            .buildIndex
        );
    }

    // =================================
    // ANIMACIONES
    // =================================

    void UpdateAnimations()
    {
        anim.SetFloat(
            "Speed",
            Mathf.Abs(movement.x)
        );

        anim.SetBool(
            "isGrounded",
            isGrounded
        );

        anim.SetBool(
            "isSliding",
            isSliding
        );

        anim.SetFloat(
            "VerticalVelocity",
            rb.linearVelocity.y
        );
    }

    // =================================
    // INTERFAZ DE UI
    // =================================

    public int ObtenerVidaActual()
    {
        return currentHealth;
    }

    // =================================
    // GIZMOS
    // =================================

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireCube(
                groundCheck.position,
                groundCheckSize
            );
        }

        Gizmos.color = Color.blue;

        Vector2 attackPos =
            (Vector2)transform.position +
            (Vector2)(
                transform.right *
                attackOffset.x
            ) +
            new Vector2(
                0,
                attackOffset.y
            );

        Gizmos.DrawWireCube(
            attackPos,
            attackSize
        );
    }
}