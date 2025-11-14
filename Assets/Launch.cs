using UnityEngine;

public class Launch : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startingSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int playerScore = 0;
        int compScore = 1;
        float yVelocity = UnityEngine.Random.Range(-1, 1);
        float xVelocity = -1f;

        if (compScore > playerScore)
        {
            xVelocity = 1f;
        }

        rb.linearVelocity = new Vector2(xVelocity * startingSpeed, yVelocity * startingSpeed);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
