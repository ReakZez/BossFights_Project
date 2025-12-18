using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    private bool isGrounded;
    public LayerMask groundMask;
    public bool IsGrounded() => isGrounded;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & groundMask) != 0)
            isGrounded = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & groundMask) != 0)
            isGrounded = false;
    }

}