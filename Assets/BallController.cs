using UnityEngine;

public class BallShooter : MonoBehaviour
{
    [Header("Launch")]
    [Tooltip("Smaller value = much tighter/shorter zigzags horizontally")]
    public float launchSpeedX = 2.2f; 
    public float launchSpeedY = 0f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(launchSpeedX, launchSpeedY);
    }
}
