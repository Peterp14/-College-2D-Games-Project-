
using UnityEngine;

public class WilliePatrolScript : MonoBehaviour
{
    [Header("Patrol")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float waitTime = 1f;

    private int currentWaypoint = 0;
    private float waitTimer = 0f;

    [Header("Vision")]
    public float visionDistance = 4f;
    public float visionAngle = 60f;
    public int rayCount = 15;
    public LayerMask visionLayers;

    private Vector2 facingDirection = Vector2.down;
    private bool playerCaught = false;

    private Animator animator;
    private SpriteRenderer sr;

    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (playerCaught || Time.timeScale == 0f)
            return;

        Patrol();
        CheckVision();
    }

    void Patrol()
    {
        if (waypoints.Length == 0)
            return;

        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            animator.SetBool("Moving", false);
            return;
        }

        Vector3 target = waypoints[currentWaypoint].position;
        target.z = transform.position.z;

        Vector2 direction =
            (target - transform.position).normalized;

        if (direction != Vector2.zero)
        {
            facingDirection = direction;

            if (direction.x != 0)
                sr.flipX = direction.x < 0;
        }

        animator.SetBool("Moving", true);

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target) < .05f)
        {
            currentWaypoint =
                (currentWaypoint + 1) % waypoints.Length;

            waitTimer = waitTime;

            animator.SetBool("Moving", false);
        }
    }

    void CheckVision()
    {
        for (int i = 0; i < rayCount; i++)
        {
            float t = rayCount > 1
                ? (float)i / (rayCount - 1)
                : .5f;

            float angle = Mathf.Lerp(
                -visionAngle / 2f,
                visionAngle / 2f,
                t);

            Vector2 rayDirection =
                Quaternion.Euler(0, 0, angle) *
                facingDirection;

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                rayDirection,
                visionDistance,
                visionLayers);

            if (hit.collider != null)
            {
                Debug.DrawLine(
                    transform.position,
                    hit.point,
                    Color.red);

                if (hit.collider.CompareTag("Player"))
                {
                    CaughtPlayer();
                    return;
                }
            }
            else
            {
                Debug.DrawRay(
                    transform.position,
                    rayDirection * visionDistance,
                    Color.green);
            }
        }
    }

    void CaughtPlayer()
    {
        playerCaught = true;

        animator.SetBool("Moving", false);

        GameManagerScript.instance.GameOver(
            "Willie caught you sneaking through his cave!");
    }
}
