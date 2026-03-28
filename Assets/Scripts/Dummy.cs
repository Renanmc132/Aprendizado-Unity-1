using System.Collections;
using UnityEditor;
using UnityEngine;

public class Dummy : MonoBehaviour
{

    [Header("Componetnes")]
    private Rigidbody2D _rb;

    [Header("Knockback")]
    private float knockbackForceX = 1f;
    private float knockbackForceY = 1f;
    private float knockbackDuration = .4f;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    

    void Update()
    {
        
    }

    public void TakeDamage(Transform player)
    {
        StartCoroutine(Knockback(player));
    }
    private IEnumerator Knockback(Transform player)
    {


        float direction = transform.position.x - player.position.x;
        direction = Mathf.Sign(direction);

        _rb.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(direction * knockbackForceX, knockbackForceY);
        _rb.AddForce(force,ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);


    }


}
