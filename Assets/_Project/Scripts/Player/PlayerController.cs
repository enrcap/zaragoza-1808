using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float staminaDuration;
    [SerializeField] private float jumpHeight;

    private float stamina;
    private bool isCrouching;

    public float SpeedMultiplier { get; set; } = 1f;
    public float StaminaMultiplier { get; set; } = 1f;

    private void Update()
    {
    }

    private void Move()
    {
    }

    private void Look()
    {
    }

    private void Jump()
    {
    }

    public void SetControlEnabled(bool enabled)
    {
    }
}
