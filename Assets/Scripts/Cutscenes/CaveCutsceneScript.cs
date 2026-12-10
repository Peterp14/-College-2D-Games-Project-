
using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class CaveCutsceneScript : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public PlayerScript player;
    public CameraScript cameraScript;
    public CanvasGroup fadeOverlay;

    [Header("Cave Rooms")]
    public GameObject[] rooms;
    public Transform[] spawnPoints;

    [System.Serializable]
    public class CameraBounds
    {
        public float minX;
        public float maxX;
        public float minY;
        public float maxY;
    }

    public CameraBounds[] roomBounds;

    public float fadeDuration = .7f;

    private int currentRoom = 0;
    private bool transitioning = false;

    [Header("Final Den")]
    public GameObject peter;
    public GameObject luke;
    public GameObject luca;
    public GameObject sam;
    public GameObject willie;

    public Transform peterDeskPosition;
    public Transform willieEncounterPosition;

    public float cutsceneMoveSpeed = 3f;

    [Header("Post Fight")]
    public GameObject defeatedWillie;
    public GameObject stephenID;
    public GameObject stephen;
    public Transform postFightPlayerSpawn;

    void Start()
    {
        dialogueRunner.AddCommandHandler("NextCaveRoom", NextRoom);
        dialogueRunner.AddCommandHandler("PeterApproachesID", PeterApproachesID);
        dialogueRunner.AddCommandHandler("WillieEmerges", WillieEmerges);

        fadeOverlay.alpha = 0;

        if (GameManagerScript.instance.restartAtFinalDen || GameManagerScript.instance.GetBool("bossDefeated"))
        {
            currentRoom = 3;

            player.transform.position = spawnPoints[currentRoom].position;
            player.transform.localScale = new Vector3(2f, 2f, 1f);

            GameManagerScript.instance.restartAtFinalDen = false;
        }

        for (int i = 0; i < rooms.Length; i++)
        {
            rooms[i].SetActive(i == currentRoom);
        }

        UpdateCameraBounds();

        if (GameManagerScript.instance.GetBool("bossDefeated"))
        {
            StartCoroutine(FinalCaveCutscene());
        }
    }

    public IEnumerator NextRoom()
    {
        if (transitioning)
            yield break;

        if (currentRoom + 1 >= rooms.Length)
            yield break;

        transitioning = true;
        player.inCutscene = true;

        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        player.GetComponent<Animator>().SetBool("Moving", false);

        WilliePatrolScript willie = rooms[currentRoom].GetComponentInChildren<WilliePatrolScript>();

        if (willie != null)
            willie.enabled = false;

        yield return Fade(1);

        rooms[currentRoom].SetActive(false);

        currentRoom++;

        player.transform.position = spawnPoints[currentRoom].position;

        if (currentRoom == 3)
        {
            player.transform.localScale = new Vector3(2f, 2f, 1f);
        }

        UpdateCameraBounds();

        rooms[currentRoom].SetActive(true);

        willie = rooms[currentRoom].GetComponentInChildren<WilliePatrolScript>();

        if (willie != null)
            willie.enabled = false;

        yield return null;

        yield return Fade(0);

        if (willie != null)
            willie.enabled = true;

        player.inCutscene = false;
        transitioning = false;
    }

    void UpdateCameraBounds()
    {
        CameraBounds bounds = roomBounds[currentRoom];

        cameraScript.SetBounds(bounds.minX, bounds.maxX, bounds.minY, bounds.maxY);
    }

    IEnumerator Fade(float target)
    {
        float start = fadeOverlay.alpha;
        float elapsed = 0;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            fadeOverlay.alpha = Mathf.Lerp(start, target, elapsed / fadeDuration);

            yield return null;
        }

        fadeOverlay.alpha = target;
    }

    IEnumerator MoveNPC(GameObject npc, Transform destination)
    {
        Animator animator = npc.GetComponent<Animator>();
        SpriteRenderer sr = npc.GetComponent<SpriteRenderer>();

        Vector3 target = destination.position;
        target.z = npc.transform.position.z;

        animator.SetBool("Moving", true);

        while (Vector2.Distance(npc.transform.position, target) > .05f)
        {
            Vector3 direction = target - npc.transform.position;

            if (Mathf.Abs(direction.x) > .05f)
                sr.flipX = direction.x < 0;

            npc.transform.position = Vector3.MoveTowards(npc.transform.position, target, cutsceneMoveSpeed * Time.deltaTime);

            yield return null;
        }

        npc.transform.position = target;
        animator.SetBool("Moving", false);
    }

    public IEnumerator PeterApproachesID()
    {
        player.inCutscene = true;

        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        player.GetComponent<Animator>().SetBool("Moving", false);

        yield return MoveNPC(peter, peterDeskPosition);

        peter.GetComponent<SpriteRenderer>().flipX = true;

        yield return new WaitForSeconds(.3f);
    }

    public IEnumerator WillieEmerges()
    {
        player.inCutscene = true;

        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        player.GetComponent<Animator>().SetBool("Moving", false);

        GameManagerScript.instance.GetComponent<AudioSource>().Stop();

        willie.SetActive(true);

        yield return new WaitForSeconds(.5f);

        yield return MoveNPC(willie, willieEncounterPosition);

        SpriteRenderer sr = sam.GetComponent<SpriteRenderer>();
        sr.flipX = false;

        yield return new WaitForSeconds(.5f);
    }

    IEnumerator FinalCaveCutscene()
    {
        // Set up the post-fight room
        player.inCutscene = true;

        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        player.GetComponent<Animator>().SetBool("Moving", false);

        willie.SetActive(false);
        defeatedWillie.SetActive(true);
        stephenID.SetActive(false);
        stephen.SetActive(false);

        player.transform.position = postFightPlayerSpawn.position;

        yield return new WaitForSeconds(1f);

        // Dialogue before removing Willie's mask
        dialogueRunner.StartDialogue("WillieDefeated");

        yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);

        // Fade out and remove the mask
        yield return Fade(1f);

        defeatedWillie.SetActive(false);
        stephen.SetActive(true);

        yield return new WaitForSeconds(.3f);

        yield return Fade(0f);

        yield return new WaitForSeconds(.5f);

        // Reveal Stephen
        dialogueRunner.StartDialogue("StephenRevealed");

        yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);

        // Fade out as everyone leaves the cave
        yield return Fade(1f);

        yield return new WaitForSeconds(.5f);

        GameManagerScript.instance.currentPeriod = GameManagerScript.TimePeriod.EndOfDay;
        GameManagerScript.instance.ChangeScene("HallAfternoon");
    }
}
