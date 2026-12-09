using UnityEngine;
using System.Collections;
using UnityEngine.Video;
using UnityEngine.UI;
public class WilliePatrolScript : MonoBehaviour
{

    public VideoPlayer deathVideo;
    public PlayerScript playerScript;

    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float waitTime = 1f;

    private int currentWaypoint = 0;
    private float waitTimer = 0f;

    public float visionDistance = 4f;
    public float reverseChance = .2f;
    private int patrolDirection = 1;

    public LayerMask visionLayers;

    private Vector2 facingDirection = Vector2.down;
    private bool playerCaught = false;

    private Animator animator;
    private SpriteRenderer sr;

    private GameManagerScript manager;

    public Transform player;
    public float chaseSpeed = 4f;
    public float catchDistance = .5f;
    public float loseSightTime = 2f;

    private bool chasing = false;
    private float loseSightTimer = 0f;
    private Vector3 lastSeenPosition;

    public bool loopPatrol = true;


    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        if (FindAnyObjectByType<GameManagerScript>() != null)
        {
            manager = FindFirstObjectByType<GameManagerScript>();

        }
    }

    void Update()
    {
        if (playerCaught || Time.timeScale == 0f)
            return;

        if (chasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
            CheckVision();
        }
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

        Vector2 direction = (target - transform.position).normalized;

        if (direction != Vector2.zero)
        {
            facingDirection = direction;

            if (direction.x != 0)
                sr.flipX = direction.x < 0;
        }

        animator.SetBool("Moving", true);

        transform.position = Vector3.MoveTowards( transform.position, target, moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target) < .05f)
        {
            if (Random.value < reverseChance)
            {
                patrolDirection *= -1;
            }

            currentWaypoint += patrolDirection;

            if (loopPatrol)
            {
                if (currentWaypoint >= waypoints.Length)
                    currentWaypoint = 0;

                if (currentWaypoint < 0)
                    currentWaypoint = waypoints.Length - 1;
            }
            else
            {
                if (currentWaypoint >= waypoints.Length)
                {
                    patrolDirection = -1;
                    currentWaypoint = Mathf.Max(0, waypoints.Length - 2);
                }
                else if (currentWaypoint < 0)
                {
                    patrolDirection = 1;
                    currentWaypoint = Mathf.Min(1, waypoints.Length - 1);
                }
            }

            waitTimer = waitTime;

            animator.SetBool("Moving", false);
        }
    }

    void CheckVision()
    {
        for (int angle = -30; angle <= 30; angle += 5)
        {
            Vector2 direction = Quaternion.Euler(0, 0, angle)
                                * facingDirection;

            RaycastHit2D hit = Physics2D.Raycast( transform.position,  direction,visionDistance, visionLayers);

            Debug.DrawRay(transform.position, direction * visionDistance, Color.green);

            if (hit.collider != null)
            {
                if (hit.collider.CompareTag("Player"))
                {
                    chasing = true;
                    loseSightTimer = 0f;
                    lastSeenPosition = player.position;
                    return;
                }
            }
        }
    }

    void ChasePlayer()
    {
        Vector2 direction =
            (player.position - transform.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction,
            visionDistance,
            visionLayers);

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            loseSightTimer = 0f;
            lastSeenPosition = player.position;

            if (Vector2.Distance(transform.position, player.position)
                <= catchDistance)
            {
                CaughtPlayer();
                return;
            }
        }
        else
        {
            loseSightTimer += Time.deltaTime;
        }

        if (loseSightTimer >= loseSightTime)
        {
            chasing = false;
            loseSightTimer = 0f;
            return;
        }

        // Move towards the last known player position
        Vector3 target = lastSeenPosition;
        target.z = transform.position.z;

        facingDirection = (target - transform.position).normalized;

        if (facingDirection.x != 0)
            sr.flipX = facingDirection.x < 0;

        animator.SetBool("Moving", true);

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            chaseSpeed * Time.deltaTime);
    }
    void CaughtPlayer()
    {
        playerCaught = true;
        chasing = false;

        animator.SetBool("Moving", false);

        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        player.GetComponent<PlayerScript>().inCutscene = true;

        player.GetComponent<Rigidbody2D>().linearVelocity =Vector2.zero;

        player.GetComponent<Animator>().SetBool("isMoving", false);

        GameManagerScript.instance.GetComponent<AudioSource>().Stop();

        RawImage videoImage = deathVideo.GetComponent<RawImage>();
        videoImage.enabled = false;

        deathVideo.gameObject.SetActive(true);

        deathVideo.Stop();
        deathVideo.Prepare();

        yield return new WaitUntil(() => deathVideo.isPrepared);

        deathVideo.Play();

        yield return new WaitUntil(() => deathVideo.frame >= 0);

        videoImage.enabled = true;

        yield return new WaitUntil(() => !deathVideo.isPlaying);

        videoImage.enabled = false;
        deathVideo.Stop();
        deathVideo.gameObject.SetActive(false);

        GameManagerScript.instance.GameOver("Willie caught you sneaking through his cave!");
    }
}
