using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    // Animator sits on the Visual child object
    [SerializeField] private Animator animator;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (animator == null || rb == null) return;

        // Measure horizontal speed only so vertical
        // fall/jump is not treated as walking
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        animator.SetFloat("MoveSpeed", v.magnitude);
    }

    public void Jumped()
    {
        if (animator == null) return;
        animator.SetTrigger("Jump");
    }
}