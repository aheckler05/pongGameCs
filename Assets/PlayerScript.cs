using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float moveSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool upPress = Input.GetKey(KeyCode.W);
        bool downPress = Input.GetKey(KeyCode.S);

        if (upPress)
        {
            transform.Translate(Vector2.up * Time.deltaTime * moveSpeed);
        }

        if (downPress)
        {
            transform.Translate(Vector2.down * Time.deltaTime * moveSpeed);
        }
    }
}
