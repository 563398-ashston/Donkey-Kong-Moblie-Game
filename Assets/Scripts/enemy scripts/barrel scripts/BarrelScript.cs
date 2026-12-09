
using UnityEngine;
using System.Collections;

public class BarrelScript : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Transform currentPoint;
    private bool hasLanded = false;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float fallingGravity = 3f;

    [Header("Teleporting")]
    [SerializeField] private float teleportChance = 0.5f;

    private bool canTeleport = true;
    private Vector2 movementDirection = Vector2.right;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentPoint = pointB;

        movementDirection = Vector2.right;
    }

    void FixedUpdate()
    {
        Collider2D col = GetComponent<Collider2D>();

        Vector2 origin = new Vector2( col.bounds.center.x, col.bounds.max.y + 0.1f);

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, col.bounds.size.y + 0.5f, groundLayer);

        if (hit.collider != null)
        {
            Vector2 direction = new Vector2(hit.normal.y, -hit.normal.x).normalized;

            if (Mathf.Sign(direction.x) != Mathf.Sign(currentPoint.position.x - rb.position.x))
            {
                direction = -direction;
            }

            movementDirection = direction;
        }

        if (hit.collider != null)
        {
            hasLanded = true;
        }

        if (hasLanded)
        {
            rb.linearVelocity = movementDirection * moveSpeed;
        }

        if (Mathf.Abs(rb.position.x - currentPoint.position.x) < 0.2f)
        {
            rb.gravityScale = fallingGravity;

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

            if (teleporter != null && teleporter.barrelCanUse)
            {
                if (Random.value <= teleportChance)
                {
                    Transform destination = teleporter.GetDestination();

                    if (destination != null)
                    {
                        rb.position = destination.position;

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

    private IEnumerator TeleportCooldown()
    {
        canTeleport = false;

        yield return new WaitForSeconds(2f);

        canTeleport = true;
    }
}
