
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 4f;
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private AudioClip jumpSound; // YENİ: Zıplama ses yuvası

    private Rigidbody rb;
    private InputAction jumpAction;
    private PlayerCarry carry;
    private PlayerAnimator anim;
    private AudioSource voice; // YENİ: Player üzerindeki hoparlör

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        carry = GetComponent<PlayerCarry>();
        jumpAction = InputSystem.actions.FindAction("Jump");
        anim = GetComponent<PlayerAnimator>();
        voice = GetComponent<AudioSource>(); // YENİ: AudioSource bileşenini bul
    }

    void Update()
    {
        if (!jumpAction.WasPressedThisFrame()) return;
        if (!IsGrounded()) return;

        float jumpMultiplier = carry != null ? carry.CurrentJumpMultiplier : 1f;

        // rb.mass ile çarparak artan kütlenin zıplamayı sıfırlamasını engelliyoruz
        Vector3 jumpImpulse = Vector3.up * (jumpForce * jumpMultiplier * rb.mass);
        rb.AddForce(jumpImpulse, ForceMode.Impulse);

        if (anim != null)
        {
            anim.Jumped();
        }
        // YENİ: Zıplama anında hafif ton farkıyla sesi çal
        if (voice != null && jumpSound != null)
        {
            voice.pitch = Random.Range(0.95f, 1.05f);
            voice.PlayOneShot(jumpSound);
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayers);
    }
}
