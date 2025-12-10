using UnityEngine;

public class NPCRespawn : MonoBehaviour
{
    public Transform[] respawnPoints;
    public float respawnDelay = 3f;

    private RagdollPopOff ragdoll;
    private SkeletonThrower thrower;
    private bool isRespawning = false;

    void Start()
    {
        ragdoll = GetComponent<RagdollPopOff>();
        thrower = GetComponent<SkeletonThrower>();
    }

    public void TriggerDeath()
    {
        if (isRespawning) return;

        isRespawning = true;
        ragdoll.Die();
        thrower.enabled = false;

        Invoke(nameof(Respawn), respawnDelay);
    }

    void Respawn()
    {
        // pick random point respawn
        Transform point = respawnPoints[Random.Range(0, respawnPoints.Length)];

        // move NPC
        transform.position = point.position;
        transform.rotation = point.rotation;

        // restore normal state
        ragdoll.ResetRagdoll();
        thrower.enabled = true;

        isRespawning = false;
    }
}
