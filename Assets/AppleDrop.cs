using UnityEngine;

public class AppleDrop : MonoBehaviour
{
    public float dropSpeed = 3f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector3.down * dropSpeed;

        if (transform.position.y < -5f)
        {
            Destroy(gameObject);
        }
    }
}
