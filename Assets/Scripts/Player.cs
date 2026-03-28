using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{

    [Header("Components")]
    private Rigidbody2D _rb;
    private Animator _animator;

    [Header("Ground Check")]
    private bool isGrounded;
    public Transform groundCheck;
    public LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [Header("Movement")]
    private float moveSpeed = 1f;
    private float horizontalInput;
    private float jumpHeight = 2.5f;
    private bool isJumping;

    [Header("Attacking")]
    private bool isAttacking;
    private float attackAnimationDuration = .8f;
    public Transform attackingPoint;
    [SerializeField] private float attackRange = .5f;
    [SerializeField] private LayerMask enemyLayer;
    private int attackDamage = 20; 
    private float attackSpeed = 1f; 
    private float nextAttack = 0f;

    [Header("Life")]
    private int maxLife = 100;
    private int life;
    private bool isHurt;
    private float hurtingAnimationDuration = .4f;

    [Header("Knockback")]
    private float knockbackForceX = 2f;
    private float knockbackForceY = 2f;
    private float knockbackDuration = .4f;
    private bool isKnockbacked;

    [Header("Animations")]
    private int currentAnimation;
    private float lockedTill;

    private int Idle = Animator.StringToHash("Player_Idle");
    private int Running = Animator.StringToHash("Player_Run");
    private int Jumping = Animator.StringToHash("Player_Jump");
    private int Falling = Animator.StringToHash("Player_Fall");
    private int Attacking = Animator.StringToHash("Player_Attack");
    private int Hurting = Animator.StringToHash("Player_Hurt");


    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        life = maxLife;
    }


    void Update()
    {
        
        Move();
        Jump();
        Attack();

        

        var animation = GetAnimation();

        isJumping = false;
        isAttacking = false;
        isHurt = false;

        if (animation == currentAnimation) return;
        _animator.CrossFade(animation, 0, 0);
        currentAnimation = animation;

    }

    public void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void Move()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        if(!isKnockbacked)
            _rb.linearVelocity = new Vector2(moveSpeed * horizontalInput, _rb.linearVelocity.y);

        if (horizontalInput != 0) transform.localScale = new Vector3(horizontalInput < 0 ? -1 : 1, 1, 1);

    }

    private void Jump()
    {

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isAttacking)
        {
            isJumping = true;
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpHeight);
        }


    }

    private void Attack()
    {

        if (Time.time >= nextAttack) 
        { 
            if (Input.GetKeyDown(KeyCode.X)) 
            { 
                isAttacking = true; 
                nextAttack = Time.time + 1f / attackSpeed; 
            } 
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
            TakeDamage(10,collision.transform);
        }
    }

    private void AttackLogic()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackingPoint.position, attackRange, enemyLayer);

        foreach(Collider2D enemy in enemies)
        {
            enemy.GetComponent<Enemy>().TakeDamage(attackDamage,transform);
        }
    }

    private int GetAnimation()
    {
        if (Time.time < lockedTill) return currentAnimation;

        if (isHurt) return LockedState(Hurting, hurtingAnimationDuration);
        if (isAttacking) return LockedState(Attacking, attackAnimationDuration);
        if (isJumping) return Jumping;

        if (isGrounded) return horizontalInput == 0 ? Idle : Running;
        return _rb.linearVelocityY > 0 ? Jumping : Falling;

        int LockedState(int sprite, float time)
        {
            lockedTill = Time.time + time;
            return sprite;
        }


    }
    
    private IEnumerator Knockback(Transform enemy)
    {

        isKnockbacked = true;

        float direction = transform.position.x - enemy.position.x;
        direction = Mathf.Sign(direction);

        _rb.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(direction * knockbackForceX, knockbackForceY);
        _rb.AddForce(force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);

        isKnockbacked = false;

    }

    public void TakeDamage(int damage, Transform enemy)
    {
        life -= damage;
        StartCoroutine(Knockback(enemy));

        isAttacking = false;

        isHurt = true;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(groundCheck.position, groundCheckRadius);
        Gizmos.DrawSphere(attackingPoint.position, attackRange);
    }

}
