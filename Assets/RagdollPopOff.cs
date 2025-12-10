using UnityEngine;

public class RagdollPopOff : MonoBehaviour
{
    public Rigidbody[] limbs;
    public Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        limbs = GetComponentsInChildren<Rigidbody>();

        SetRagdoll(false);   // Start alive
    }

    public void Die()
    {
        animator.enabled = false;
        SetRagdoll(true);
    }

    public void ResetRagdoll()
    {
        SetRagdoll(false);
        animator.enabled = true;
    }

    void SetRagdoll(bool active)
    {
        foreach (var limb in limbs)
        {
            limb.isKinematic = !active;
        }
    }
}
