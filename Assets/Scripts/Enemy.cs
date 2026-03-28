using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [Header("Component")]
    private Rigidbody2D _rb;
    private Animator _animator;
    public Transform player;
    private CapsuleCollider2D _collision;

    [Header("Movement")]
    private float moveSpeed = 1f;
    public Transform[] points;
    private int i;

    [Header("Life")]
    private int maxLife = 100;
    private int life;
    private bool isHurt;
    private float hurtingAnimationDuration = .4f;
    public bool isDead;
    private float diyngAnimationDuration = 1f;
    private bool dieAnimation;

    [Header("Attack")]
    private bool isAttacking;
    private float attackAnimationDuration = .8f;
    public Transform attackingPoint;
    [SerializeField] private float attackRange = .1f;
    [SerializeField] private LayerMask playerLayer;
    private int attackDamage = 20;
    private float attackSpeed = 1f;
    private float nextAttack = 0f;
    private float attackDistance = .15f;
    private bool attackingAnimation;


    [Header("Animations")]
    private int currentAnimation;
    private float lockedTill;

    private int Running = Animator.StringToHash("Player_Run");
    private int Jumping = Animator.StringToHash("Player_Jump");
    private int Falling = Animator.StringToHash("Player_Fall");
    private int Attacking = Animator.StringToHash("Enemy_Attack");
    private int Hurting = Animator.StringToHash("Player_Hurt");
    private int Diyng = Animator.StringToHash("Player_Death");

    [Header("Knockback")]
    private float knockbackForceX = 2f;
    private float knockbackForceY = 2f;
    private float knockbackDuration = .4f;
    private bool isKnockbacked;
    private Coroutine knockbackCoroutine;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _collision = GetComponent<CapsuleCollider2D>();
    }

    private void Start()
    {
        life = maxLife;
    }

    void Update()
    {
        if(!isDead)
            Attack();

        if(life <= 0)
            Die();
        

        var animation = GetAnimation();

        isAttacking = false;
        isHurt = false;
        dieAnimation = false;

        if (animation == currentAnimation) return;
        _animator.CrossFade(animation, 0, 0);
        currentAnimation = animation;

    }

    private void FixedUpdate()
    {
        if (!isDead)
            Move();
    }

    private void Attack()
    {
        if (Time.time >= nextAttack)
        {
            if (Vector2.Distance(player.position, this.transform.position) < attackDistance)
            {
                StartAttack();
                nextAttack = Time.time + 1f / attackSpeed;
            }
        }
    }

    private void Move()
    {

        if (!attackingAnimation && !isKnockbacked)
        {
             transform.position = Vector2.MoveTowards(transform.position, points[i].position,moveSpeed * Time.deltaTime);
        }

        if (Vector2.Distance(transform.position, points[i].position) < 0.1f)
        {
            i++;
            if (i == points.Length)
                i = 0; 
        }

        transform.localScale = new Vector3((transform.position.x - points[i].position.x) < 0f ? 1 : -1, 1, 1);

    }

    private void Die()
    {
        dieAnimation = true;
        isDead = true;
        gameObject.tag = "Untagged";
    }


    public void AttackLogic()
    {
        Collider2D[] player = Physics2D.OverlapCircleAll(attackingPoint.transform.position,attackRange);

        foreach(Collider2D p in player)
        {
            p.GetComponent<Player>().TakeDamage(attackDamage, this.transform);
        }
    }

    public int GetAnimation()
    {
        if (Time.time < lockedTill) return currentAnimation;

        if (dieAnimation) return LockState(Diyng, diyngAnimationDuration);
        if (isHurt) return LockState(Hurting, hurtingAnimationDuration);
        if (attackingAnimation) return Attacking;
        if (!isDead) return Running;

        return Diyng;

        int LockState(int sprite, float time){
            lockedTill = Time.time + time;
            return sprite;
        }
    }

    public void TakeDamage(int damage, Transform player)
    {
        life -= damage;
        attackingAnimation = false;
        isAttacking = false;
        isHurt = true;

        


        if (knockbackCoroutine != null)
            StopCoroutine(knockbackCoroutine);

        knockbackCoroutine = StartCoroutine(Knockback(player));
    }
    private IEnumerator Knockback(Transform player)
    {

        isKnockbacked = true;

        float direction = transform.position.x - player.position.x;
        direction = Mathf.Sign(direction);

        _rb.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(direction * knockbackForceX, knockbackForceY);
        _rb.AddForce(force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);

        isKnockbacked = false;
        knockbackCoroutine = null;

    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(attackingPoint.position, attackRange);
    }


    public void StartAttack()
    {
        attackingAnimation = true;
    }

    public void EndAttack()
    {
        attackingAnimation = false;
    }

}
