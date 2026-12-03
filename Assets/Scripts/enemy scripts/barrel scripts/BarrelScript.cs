
using UnityEngine;

public class BarrelScript: MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Transform currentPoint;

    [SerializeField] private float speed = 2f;

    [SerializeField] private float teleportChance = 0.5f;

    private bool canTeleport = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentPoint = pointB;
    }

    void FixedUpdate()
    {
        Collider2D col = GetComponent<Collider2D>();

        Vector2 origin = new Vector2(col.bounds.center.x, col.bounds.max.y + 0.1f);

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, col.bounds.size.y + 0.5f, groundLayer);

        if (hit.collider != null)
        {
            Vector2 direction = new Vector2(hit.normal.y, -hit.normal.x).normalized;

            // Make sure we move towards our target
            if (Mathf.Sign(direction.x) != Mathf.Sign(currentPoint.position.x - rb.position.x))
            {
                direction = -direction;
            }

            rb.linearVelocity = direction * speed;
        }

        // Check if we have reached the waypoint
        if (Mathf.Abs(rb.position.x - currentPoint.position.x) < 0.2f)
        {
            if (currentPoint == pointA)
            {
                currentPoint = pointB;
            }
            else
            {
                currentPoint = pointA;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Teleporter") && canTeleport)
        {
            Teleporter teleporter = collision.GetComponent<Teleporter>();

            // Check if enemies are allowed to use this teleporter
            if (teleporter != null && teleporter.barrelCanUse)
            {
                if (Random.value <= teleportChance)
                {
                    Transform destination = teleporter.GetDestination();

                    if (destination != null)
                    {
                        rb.position = destination.position;
                        rb.linearVelocity = Vector2.zero;

                        if (currentPoint == pointA)
                        {
                            currentPoint = pointB;

                        }
                        else
                        {
                            currentPoint = pointA;
                        }

                        StartCoroutine(TeleportCooldown());
                    }
                }
            }
        }
    }

    private System.Collections.IEnumerator TeleportCooldown()
    {
        canTeleport = false;

        yield return new WaitForSeconds(2f);

        canTeleport = true;
    }
}