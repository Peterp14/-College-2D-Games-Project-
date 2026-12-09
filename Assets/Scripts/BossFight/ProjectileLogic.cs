using UnityEngine;
using System.Collections;
using UnityEngine.Rendering.UI;


public class ProjectileLogic : MonoBehaviour
{
    private GameObject player;
    private Vector2 playerPosition;
    private BossPlayerScript playerScript;
    private Rigidbody2D _rbody;
    private BossFightManagerScript manager;
    public float speed;
    public float rainSpeed;
   
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (manager == null)
        {
            manager = FindAnyObjectByType<BossFightManagerScript>();
        }

        player = GameObject.FindGameObjectWithTag("Player");
        playerScript = player.GetComponent<BossPlayerScript>(); 
        _rbody = GetComponent<Rigidbody2D>();

        LaunchHandler(); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LaunchHandler()
    {
        if (manager.rain)
            LaunchDown();
        else
            LaunchAtPlayer(); 
    }

    //get the player posotion and have projectile move at that point with constant speed 
    void LaunchAtPlayer()
    {

        playerPosition = player.transform.position;

        Vector2 direction = (playerPosition - (Vector2)transform.position).normalized;

        _rbody.linearVelocity = direction * speed;

        // Rotate triangle so its point faces its travel direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);

    }

    //have projectile move straight down with constant speed 
    void LaunchDown()
    {
        Vector2 direction = Vector2.down;

        _rbody.linearVelocity = direction * rainSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!playerScript.flash)
            {
                playerScript.health--;
                playerScript.StartCoroutine(playerScript.FlashPlayer());
            }
            Destroy(gameObject);
        }

        if (collision.CompareTag("Shield"))
        {
            manager.PlayBlockSound(); 
            Destroy(gameObject);
        }

    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
