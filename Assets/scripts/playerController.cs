using UnityEngine;

public class playerController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb2d;
    [SerializeField] private Vector2 debugVelocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        playerMove();
        debugVelocity = rb2d.linearVelocity;
    }

    void playerMove()
    {
        float x = Input.GetAxisRaw("Horizontal");
        rb2d.linearVelocity = new Vector2(x * speed, rb2d.linearVelocity.y);
    }
}