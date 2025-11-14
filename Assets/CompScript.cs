using UnityEngine;

public class CompScript : MonoBehaviour
{
    public float moveSpeed2;
 
    private Vector2 forwardDirection = Vector2.right;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {    
        ball = GameObject.FindWithTag("Launch").GetComponent<Launch>();
    }
    

    // Update is called once per frame
    void Update()
    {
        float targetYPos = newYPos();
        transform.position = new Vector3(transform.position.x, newYPos(), transform.position.z);
    }
   private Launch ball;
    private float newYPos() {
        float result = transform.position.y;

       // if (BallIncoming()) {
            result = Mathf.MoveTowards(transform.position.y, ball.transform.position.y, moveSpeed2 * Time.deltaTime);
    //    }
        return result;
    }
 /*   private bool BallIncoming()
    {
        float posX = Vector2.Dot(ball.rb.linearVelocity, forwardDirection);
        return posX > 0f;
    }
    */
}
