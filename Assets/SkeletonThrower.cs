using System.Collections.Generic;
using UnityEngine;


public class SkeletonThrower : MonoBehaviour
{
    public Transform handPoint;        
    public Transform playerTarget;     
    public GameObject ballPrefab;      
    public float throwForce = 12f;     
    public float throwCooldown = 2f;   

    private float cooldownTimer = 0f;

    [Header("Animation")]
    public RuntimeAnimatorController animatorController;
    private Animator animator;

    // limit bola
    public int maxBalls = 3;
    private Queue<GameObject> ballQueue = new Queue<GameObject>();

    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
            animator = gameObject.AddComponent<Animator>();

        animator.runtimeAnimatorController = animatorController;
    }

    void Update()
    {
        // Always face the player
        Vector3 lookDirection = playerTarget.position - transform.position;
        lookDirection.y = 0;
        transform.rotation = Quaternion.LookRotation(lookDirection);

        // Throw cooldown
        cooldownTimer += Time.deltaTime;

        if (cooldownTimer >= throwCooldown)
        {
            ThrowBall();
            cooldownTimer = 0f;
        }
    }

    void ThrowBall()
    {
        // Spawn ball
        GameObject ball = Instantiate(ballPrefab, handPoint.position, Quaternion.identity);
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        // agar hanya 3 bola musuh bisa ada di lapangan
        ballQueue.Enqueue(ball);
        if (ballQueue.Count > maxBalls)
        {
            GameObject oldBall = ballQueue.Dequeue();
            Destroy(oldBall);
        }

        // Throw
        Vector3 direction = (playerTarget.position - handPoint.position).normalized;
        rb.AddForce(direction * throwForce, ForceMode.VelocityChange);

        animator.SetTrigger("Reload");
    }

    void OnCollisionEnter(Collision col)
{
    if (col.gameObject.CompareTag("Dodgeball"))
    {
        GetComponent<NPCRespawn>().TriggerDeath();
    }
}
}
