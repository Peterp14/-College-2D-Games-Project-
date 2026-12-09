
using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class BattleTransitionScript : MonoBehaviour
{
    public PlayerScript player;
    public DialogueRunner dialogueRunner;

    public GameObject battleBackground;
    public GameObject shield;

    public AudioSource audioSource;
    public AudioClip encounterSound;

    public string battleScene = "BossFight";

    public float flashTime = .15f;
    public int flashCount = 3;
    public float shieldMoveDuration = .6f;
    public float shieldYOffset = -1.5f;

    private bool transitioning = false;

    void Start()
    {
        dialogueRunner.AddCommandHandler("StartBattle", StartBattle);

        battleBackground.SetActive(false);
        shield.SetActive(false);
    }

    public IEnumerator StartBattle()
    {
        if (transitioning)
            yield break;

        transitioning = true;
        player.inCutscene = true;

        player.GetComponent<Rigidbody2D>().linearVelocity =Vector2.zero;

        player.GetComponent<Animator>().SetBool("isMoving", false);

        // Stop the GameManager's audio
        GameManagerScript.instance.GetComponent<AudioSource>().Stop();

        if (audioSource != null && encounterSound != null)
            audioSource.PlayOneShot(encounterSound);

        if (audioSource != null && encounterSound != null)
            audioSource.PlayOneShot(encounterSound);

        yield return new WaitForSeconds(.5f);


        Camera cam = Camera.main;

        SpriteRenderer playerSR = player.GetComponent<SpriteRenderer>();

        SpriteRenderer backgroundSR = battleBackground.GetComponent<SpriteRenderer>();

        SpriteRenderer shieldSR = shield.GetComponent<SpriteRenderer>();

        int originalSortingOrder = playerSR.sortingOrder;
        int originalSortingLayer = playerSR.sortingLayerID;

        playerSR.sortingLayerID = backgroundSR.sortingLayerID;
        playerSR.sortingOrder = backgroundSR.sortingOrder + 1;

        shieldSR.sortingLayerID = backgroundSR.sortingLayerID;
        shieldSR.sortingOrder = backgroundSR.sortingOrder + 2;

        battleBackground.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y,battleBackground.transform.position.z);

        shield.transform.position = new Vector3(playerSR.bounds.center.x, playerSR.bounds.center.y-.2f,shield.transform.position.z);

        battleBackground.SetActive(true);
        GetComponent<Canvas>().enabled = false;

        // Flash between player and shield
        for (int i = 0; i < flashCount; i++)
        {
            shield.SetActive(false);

            yield return new WaitForSeconds(flashTime);

            shield.SetActive(true);

            yield return new WaitForSeconds(flashTime);
        }

        playerSR.enabled = false;
        shield.SetActive(true);

        playerSR.sortingLayerID = originalSortingLayer;
        playerSR.sortingOrder = originalSortingOrder;

        yield return new WaitForSeconds(.2f);

        Vector3 start = shield.transform.position;

        Vector3 destination = new Vector3( cam.transform.position.x,cam.transform.position.y + shieldYOffset,start.z);

        float elapsed = 0f;

        while (elapsed < shieldMoveDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / shieldMoveDuration);

            shield.transform.position = Vector3.Lerp(start, destination, t);

            yield return null;
        }

        shield.transform.position = destination;

        yield return new WaitForSeconds(.15f);

        GameManagerScript.instance.ChangeScene(battleScene);
        GameManagerScript.instance.inBossFight = true; 
    }
}
