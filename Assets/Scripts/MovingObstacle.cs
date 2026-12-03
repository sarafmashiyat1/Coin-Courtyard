using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingObstacle : MonoBehaviour
{
    public float moveDistance = 1.75f;
    public float moveSpeed = 2f;

    private Rigidbody body;
    private Vector3 startPosition;
    private float elapsedTime;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        startPosition = body.position;
    }

    void FixedUpdate()
    {
        elapsedTime += Time.fixedDeltaTime;

        // Start raised, then lower and raise the gate repeatedly.
        float offset = Mathf.Cos(elapsedTime * moveSpeed)
                       * moveDistance;

        Vector3 nextPosition = startPosition
                               + Vector3.up * offset;

        body.MovePosition(nextPosition);
    }
}