using UnityEngine;

public class MovingTerrain : MonoBehaviour
{
    public float wallCheckDistance;
    public float speed = 4f;
    public Rigidbody2D rb;

    public LayerMask wallMask;
    private float WaitBeforeHitAgain;
    public float setWaitForHitTimer = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        movement();
        Hit();
        WaitBeforeHitAgain += Time.fixedDeltaTime;
        if (Hit() == true && WaitBeforeHitAgain > setWaitForHitTimer)
        {
            speed *= -1;
            WaitBeforeHitAgain = 0;
        }
    }

    bool Hit()
    {
        bool isBouncingLeft = Physics2D.Raycast(transform.position, Vector2.left, wallCheckDistance, wallMask);
        bool isBouncingRight = Physics2D.Raycast(transform.position, Vector2.right, wallCheckDistance, wallMask);

       return isBouncingLeft || isBouncingRight;
    }
    private void movement()
    {
        rb.linearVelocityX = speed;
    }


    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Moving"))
    //    {
            
    //    }
    //}
}
