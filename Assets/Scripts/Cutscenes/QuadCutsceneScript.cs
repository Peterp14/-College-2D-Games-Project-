using UnityEngine;
using System.Collections;
using Yarn.Unity;


public class QuadCutsceneScript : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    private GameManagerScript manager;

    public CameraScript cameraScript;
    public PlayerScript player;

    public GameObject willie;

    public GameObject peter;

    public GameObject luke;

    public Transform playerLunchSpawn;
    public Transform playerChapelSpawn;
    public Transform playerKetRecSpawn;


    public GameObject ChapelSkipper;

    public GameObject greg;

    public GameObject ParticleObject;


    private ParticleSystem ChapelSkipperParticles;

    private BoxCollider2D willieBox;

    public Transform[] williePath;

    public float moveSpeed = 10f;

    public GameObject spikeball;
    public Transform samT;
    public Transform samBallPosition;
    public Transform samStartPosition;
    public Transform samExitPosition;

    public GameObject speaker;

    public GameObject spikeBallDude;


    public GameObject sam;

    public Transform spikeballPlayer;

    public float ballSpeed = 2f;
    public float bounceHeight = 1.5f;

    private bool spikeballPaused = false;

    public GameObject luca;
    public Transform lucaBushPosition;
    public GameObject spikeballNet;
    public Transform lucaStartPosition;

    [Header("Creeking Afternoon")]
    public GameObject coffeeGirl;
    public Transform lucaAfternoonPosition, samAfternoonPosition, peterAfternoonPosition, lukeAfternoonPosition;
    public Transform coffeeGirlSpawnPosition, coffeeGirlProposalPosition;
    public Transform afternoonSpikeballPosition, lucaEscapePosition;
    public Transform creekEntrancePosition;
    public GameObject creekArea;
    public CanvasGroup fadeOverlay;
    public Transform creekPlayerPosition, creekLucaPosition, creekCoffeeGirlPosition;
    public Transform creekSamPosition, creekPeterPosition, creekLukePosition;
    public Transform creekWaterPosition;
    public Camera creekCamera;
    private float fadeDuration = .7f;
    private float carrySpeed = 4f;
    private float carryAngle = 90f;
    private float swingDistance = .35f;
    private int carrySortingBoost = 20;
    public float creekCharacterScale = 1.3f;

    public GameObject splashPrefab;

    public Transform creekBlockedPosition;
    public Transform creekBlockedCoffeeGirlPosition;
    public Transform playerConfrontPosition;
    public Transform peterConfrontPosition;
    public Transform lucaConfrontPosition;
    public Transform samConfrontPosition;
    public Transform lukeConfrontPosition;
    public Transform playerDenPosition;
    public Transform peterDenPosition;
    public Transform lucaDenPosition;
    public Transform samDenPosition;
    public Transform lukeDenPosition;
    public Camera denCamera;

    public float denCharacterScale;


    void Start()
    {

        if (FindFirstObjectByType<DialogueRunner>() != null)
        {
            dialogueRunner = FindFirstObjectByType<DialogueRunner>();
            dialogueRunner.AddCommandHandler("Snitching", Snitching);
            dialogueRunner.AddCommandHandler("BeginProposal", BeginProposal);
            dialogueRunner.AddCommandHandler("LucaEscape", LucaEscape);
            dialogueRunner.AddCommandHandler<int>("GoCreek", GoCreek);
            dialogueRunner.AddCommandHandler("ThrowLuca", ThrowLuca);
            dialogueRunner.AddCommandHandler("ThrowCoffeeGirl", ThrowCoffeeGirl);
            dialogueRunner.AddCommandHandler("ThrowPlayer", ThrowPlayer);
            dialogueRunner.AddCommandHandler("PauseSpikeball", PauseSpikeball);
            dialogueRunner.AddCommandHandler("ResumeSpikeball", ResumeSpikeball);
            dialogueRunner.AddCommandHandler("SamGetsBall", SamGetsBall);
            dialogueRunner.AddCommandHandler("removeSpeaker", removeSpeaker);
            dialogueRunner.AddCommandHandler("LucaToBush", LucaToBush);
            dialogueRunner.AddCommandHandler("removeSpikeballNet", removeSpikeballNet);
            dialogueRunner.AddCommandHandler("FailedLift", FailedLift);
            dialogueRunner.AddCommandHandler("FinishCreeking", FinishCreeking);
            dialogueRunner.AddCommandHandler("WillieConfrontSetOff", WillieConfrontSetOff);
        }

        if (FindAnyObjectByType<GameManagerScript>() != null)
        {
            manager = FindFirstObjectByType<GameManagerScript>();

        }

        ChapelSkipperParticles = ParticleObject.GetComponent<ParticleSystem>();

        willieBox = willie.GetComponent<BoxCollider2D>();

        bool peterEvent = GameManagerScript.instance.currentPeriod == GameManagerScript.TimePeriod.Afternoon
            && !GameManagerScript.instance.GetBool("hasChapelPass");


        if (peterEvent)
        {
            peter.SetActive(true);
        }

        if (GameManagerScript.instance.currentPeriod == GameManagerScript.TimePeriod.Chapel)
        {
            ChapelSkipper.transform.position = new Vector2(3.42f, 1.19f);
            if (manager.GetBool("spikeballPlan"))
            {
                if (manager.GetBool("hasSpikeball"))
                {
                    luca.transform.position = lucaStartPosition.position;
                }
                else
                {
                    luca.transform.position = lucaBushPosition.position;
                }
            }

            if (manager.GetBool("hasSpikeball"))
            {
                sam.transform.position = samBallPosition.position;
                spikeball.SetActive(false);
                PauseSpikeball();
            }

            if (manager.GetBool("hasSpikeballNet"))
            {
                spikeballNet.SetActive(false);
            }
        }

        if (GameManagerScript.instance.currentPeriod == GameManagerScript.TimePeriod.Afternoon)
        {
            ChapelSkipper.transform.position = new Vector2(4.77f, -16.31f);

            if (manager.GetBool("skipperDead"))
                ChapelSkipper.SetActive(false);
            // player.transform.position = playerLunchSpawn.position;
        }

        if (GameManagerScript.instance.previousScene == "Chapel")
        {
            player.transform.position = playerChapelSpawn.position;

        }
        else if (GameManagerScript.instance.previousScene == "Ketrec")
        {
            player.transform.position = playerKetRecSpawn.position;
        }
        else if (GameManagerScript.instance.previousScene == "Lunch")
        {
            player.transform.position = playerLunchSpawn.position;
        }


        if (GameManagerScript.instance.currentPeriod == GameManagerScript.TimePeriod.Chapel)
        {
            spikeball.SetActive(true);
            StartCoroutine(SpikeballLoop());
        }
        else
        {
            luke.SetActive(false);
            sam.SetActive(false);
            greg.SetActive(false);
            spikeball.SetActive(false);
            speaker.SetActive(false);
            spikeBallDude.SetActive(false);
        }

        if (!manager.GetBool("postersHung"))
        {
            luke.SetActive(false);
        }

        if (manager.actionsRemaining == 5)
            player.transform.position = playerLunchSpawn.position;

        if (coffeeGirl != null) coffeeGirl.SetActive(false);
        if (creekArea != null) creekArea.SetActive(false);
        if (creekCamera != null) creekCamera.gameObject.SetActive(false);
        if (denCamera != null) denCamera.gameObject.SetActive(false);
        if (fadeOverlay != null) fadeOverlay.alpha = 0;
        if (manager.IsPeriod("Afternoon") && manager.GetBool("lucaPath"))
            SetupCreekingAfternoon();

        if(manager.GetBool("gatheringPeople"))
        {
            player.transform.position = playerConfrontPosition.position;
            peter.transform.position = peterConfrontPosition.position;
            peter.SetActive(true);
        }

        if(manager.GetBool("SamGot"))
        {
            sam.transform.position = samConfrontPosition.position;
            sam.SetActive(true);
            spikeball.SetActive(false);
            speaker.SetActive(false);
            spikeBallDude.SetActive(false);
        }
        if (manager.GetBool("LukeGot"))
        {
            luke.transform.position = lukeConfrontPosition.position;
            luke.SetActive(true);
        }
        if (manager.GetBool("LucaGot"))
        {
            luca.transform.position = lucaConfrontPosition.position;
            luca.SetActive(true);
        }

    }

    public IEnumerator WillieDeath()
    {
        Animator animator = willie.GetComponent<Animator>();
        animator.SetBool("Moving", true);

        player.inCutscene = true;
        // Match the player's X position, keeping Willie's current Y
        willie.transform.position = new Vector3(
            player.transform.position.x,
            willie.transform.position.y,
            willie.transform.position.z
        );

        willie.SetActive(true);

        // Move Willie to just below the player
        Vector3 destination = new Vector3(
            player.transform.position.x,
            player.transform.position.y - 1.5f,
            willie.transform.position.z
        );

        while (Vector3.Distance(willie.transform.position, destination) > 0.05f)
        {
            willie.transform.position = Vector3.MoveTowards(
                willie.transform.position,
                destination,
                10f * Time.deltaTime
            );

            yield return null;
        }

        willie.transform.position = destination;

        // Start dialogue
        //dialogueRunner.StartDialogue("WillieDeath");

        //yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
        player.inCutscene = true;

    }

    public IEnumerator PeterCreditCutscene()
    {
        player.inCutscene = true;

        Transform playerPosition = player.transform;
        Animator animator = player.GetComponent<Animator>();
        SpriteRenderer sprite = player.GetComponent<SpriteRenderer>();
        BoxCollider2D bc = player.GetComponent<BoxCollider2D>();

        // Peter calls the player over
        dialogueRunner.StartDialogue("PeterCallsPlayer");

        yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);

        yield return new WaitForSeconds(0.5f);

        sprite.flipX = true;
        animator.SetBool("isMoving", true);
        bc.enabled = false;

        Vector3 yDestination = new Vector3(playerPosition.position.x, peter.transform.position.y, playerPosition.position.z);

        while (Vector2.Distance(playerPosition.position, yDestination) > 0.05f)
        {
            playerPosition.position = Vector3.MoveTowards(playerPosition.position, yDestination, 4f * Time.deltaTime);

            yield return null;
        }

        playerPosition.position = yDestination;

        Vector3 xDestination = new Vector3(peter.transform.position.x + 1f, peter.transform.position.y, playerPosition.position.z);

        //sprite.flipX = xDestination.x < playerPosition.position.x;

        while (Vector2.Distance(playerPosition.position, xDestination) > 0.05f)
        {
            playerPosition.position = Vector3.MoveTowards(
                playerPosition.position,
                xDestination,
                4f * Time.deltaTime
            );

            yield return null;
        }

        playerPosition.position = xDestination;

        animator.SetBool("isMoving", false);

        //sprite.flipX = peter.transform.position.x < playerPosition.position.x;

        dialogueRunner.StartDialogue("PeterCredit");

        yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);

        player.inCutscene = false;
        bc.enabled = true;

    }

    public IEnumerator LukePartyQuad()
    {
        player.inCutscene = true;

        Transform playerPosition = player.transform;
        Animator animator = player.GetComponent<Animator>();
        SpriteRenderer sprite = player.GetComponent<SpriteRenderer>();

        // Luke calls the player over
        dialogueRunner.StartDialogue("LukeCallsPlayer");

        yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);

        yield return new WaitForSeconds(0.5f);

        sprite.flipX = true;
        animator.SetBool("isMoving", true);

        Vector3 yDestination = new Vector3(playerPosition.position.x, luke.transform.position.y, playerPosition.position.z);

        while (Vector2.Distance(playerPosition.position, yDestination) > 0.05f)
        {
            playerPosition.position = Vector3.MoveTowards(playerPosition.position, yDestination, 4f * Time.deltaTime);

            yield return null;
        }

        playerPosition.position = yDestination;

        Vector3 xDestination = new Vector3(luke.transform.position.x + 1f, luke.transform.position.y, playerPosition.position.z);

        //sprite.flipX = xDestination.x < playerPosition.position.x;

        while (Vector2.Distance(playerPosition.position, xDestination) > 0.05f)
        {
            playerPosition.position = Vector3.MoveTowards(
                playerPosition.position,
                xDestination,
                4f * Time.deltaTime
            );

            yield return null;
        }

        playerPosition.position = xDestination;

        animator.SetBool("isMoving", false);

        //sprite.flipX = peter.transform.position.x < playerPosition.position.x;

        dialogueRunner.StartDialogue("LukeQuadPlan");

        yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);

        player.inCutscene = false;
    }

    public IEnumerator Snitching()
    {
        player.inCutscene = true;

        willie.transform.position = new Vector3(
            ChapelSkipper.transform.position.x,
            willie.transform.position.y,
            willie.transform.position.z
        );

        willie.SetActive(true);
        willieBox.enabled = false;
        Animator animator = willie.GetComponent<Animator>();
        animator.SetBool("Moving", true);

        // Move Willie to just below the Chapel Skipper
        Vector3 destination = new Vector3(
            ChapelSkipper.transform.position.x,
            ChapelSkipper.transform.position.y + 2.25f,
            willie.transform.position.z
        );

        while (Vector3.Distance(willie.transform.position, destination) > 0.05f)
        {
            willie.transform.position = Vector3.MoveTowards(
                willie.transform.position,
                destination,
                10f * Time.deltaTime
            );
            if (ChapelSkipper.activeSelf && willie.transform.position.y > ChapelSkipper.transform.position.y - 0.5f)
            {
                if (ChapelSkipper.activeSelf)
                {
                    ChapelSkipperParticles.Play();
                }

                ChapelSkipper.SetActive(false);
            }

            yield return null;
        }

        willie.transform.position = destination;
        animator.SetBool("Moving", false);

        //yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
        willieBox.enabled = true;
        player.inCutscene = false;
        manager.SetFlag("skipperDead", true);

    }

    public IEnumerator WillieToChapel()
    {
        player.inCutscene = true;
        willieBox.enabled = false;


        Transform characterPosition = willie.transform;
        Animator animator = willie.GetComponent<Animator>();
        SpriteRenderer sprite = willie.GetComponent<SpriteRenderer>();

        cameraScript.SetTarget(characterPosition);

        yield return new WaitForSeconds(0.5f);

        willie.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        animator.SetBool("Moving", true);

        sprite.flipX = true;

        foreach (Transform point in williePath)
        {
            //if (point.position.x < characterPosition.position.x)
            //{
            //    sprite.flipX = false;
            //}
            //else if (point.position.x > characterPosition.position.x)
            //{
            //    sprite.flipX = true;
            //}
            //else if (point.position.y < characterPosition.position.y)
            //{
            //    sprite.flipX = false;
            //}

            while (Vector2.Distance(characterPosition.position, point.position) > 0.05f)
            {
                characterPosition.position = Vector2.MoveTowards(
                    characterPosition.position,
                    point.position,
                    moveSpeed * Time.deltaTime
                );

                yield return null;
            }

            characterPosition.position = point.position;
        }

        //animator.SetBool("Moving", false);

        yield return new WaitForSeconds(0.5f);

        //dialogueRunner.StartDialogue(dialogueNode);


        yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
        willie.SetActive(false);
        yield return StartCoroutine(cameraScript.ReturnToPlayer());
        willieBox.enabled = true;
        player.inCutscene = false;
    }

    private IEnumerator SpikeballLoop()
    {
        Transform start = samT;
        Transform end = spikeballPlayer;

        while (true)
        {
            float progress = 0f;

            while (progress < 1f)
            {
                // Pause whenever dialogue is running
                if (dialogueRunner.IsDialogueRunning || spikeballPaused)
                {
                    yield return null;
                    continue;
                }

                progress += Time.deltaTime * ballSpeed;
                progress = Mathf.Clamp01(progress);

                // Move horizontally between players
                Vector3 position = Vector3.Lerp(
                    start.position,
                    end.position,
                    progress
                );

                // Create a bouncing arc
                float arc = -Mathf.Sin(progress * Mathf.PI) * bounceHeight;

                position.y += arc;

                spikeball.transform.position = position;

                yield return null;
            }

            // Swap the players so the ball travels back
            Transform temp = start;
            start = end;
            end = temp;
        }
    }

    public void PauseSpikeball()
    {
        spikeballPaused = true;
    }

    public void ResumeSpikeball()
    {
        spikeballPaused = false;
    }


    public IEnumerator SamGetsBall()
    {
        player.inCutscene = true;

        // Stop the normal Spikeball animation
        PauseSpikeball();

        BoxCollider2D bc = sam.GetComponent<BoxCollider2D>();
        bc.enabled = false;

        // Move the ball from its current position to the left
        Vector3 ballStart = spikeball.transform.position;
        Vector3 ballEnd = samBallPosition.position;

        float duration = 0.7f;
        float elapsed = 0f;
        float arcHeight = 2f;

        // Animate the ball flying away
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            Vector3 position = Vector3.Lerp(ballStart, ballEnd, progress);

            position.y += Mathf.Sin(progress * Mathf.PI) * arcHeight;

            spikeball.transform.position = position;

            yield return null;
        }

        spikeball.transform.position = ballEnd;

        // Luca secretly takes the ball
        if (manager.GetBool("spikeballPlan"))
        {
            yield return new WaitForSeconds(0.2f);

            spikeball.SetActive(false);
            manager.SetFlag("hasSpikeball", true);

            yield return StartCoroutine(LucaReturns());
        }

        // Sam reacts and runs after it
        yield return new WaitForSeconds(0.4f);

        Transform samTransform = sam.transform;
        Animator animator = sam.GetComponent<Animator>();
        SpriteRenderer sprite = sam.GetComponent<SpriteRenderer>();

        sprite.flipX = true;
        animator.SetBool("Moving", true);

        while (Vector2.Distance(samTransform.position, samBallPosition.position) > 0.05f)
        {
            samTransform.position = Vector2.MoveTowards(
                samTransform.position,
                samBallPosition.position,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        samTransform.position = samBallPosition.position;
        animator.SetBool("Moving", false);

        spikeball.SetActive(false);

        manager.SetFlag("samGettingBall", true);
        manager.SetFlag("samGettingBallAt", manager.actionsRemaining);

        bc.enabled = true;

        player.inCutscene = false;
    }


    public IEnumerator SamReturns()
    {
        if (manager.GetBool("hasSpikeball"))
        {
            yield break;
        }

        player.inCutscene = true;

        Transform samTransform = sam.transform;
        Animator animator = sam.GetComponent<Animator>();
        SpriteRenderer sprite = sam.GetComponent<SpriteRenderer>();

        sprite.flipX = false; // Face right

        animator.SetBool("Moving", true);

        while (Vector2.Distance(samTransform.position, samStartPosition.position) > 0.05f)
        {
            samTransform.position = Vector2.MoveTowards(
                samTransform.position,
                samStartPosition.position,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        samTransform.position = samStartPosition.position;

        animator.SetBool("Moving", false);

        // Resume the Spikeball animation
        spikeball.transform.position = samT.position;
        spikeball.SetActive(true);
        ResumeSpikeball();

        manager.SetFlag("samGettingBall", false);
        manager.SetFlag("samGettingBallAt", -1);

        if (manager.GetBool("speakerStolen"))
        {
            dialogueRunner.StartDialogue("SamLostSpeaker");
            yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
            sprite.flipX = false;
            animator.SetBool("Moving", true);
            spikeball.SetActive(false);


            while (Vector2.Distance(samTransform.position, samExitPosition.position) > 0.05f)
            {
                samTransform.position = Vector2.MoveTowards(
                    samTransform.position,
                    samExitPosition.position,
                    moveSpeed * Time.deltaTime
                );

                yield return null;
            }

            samTransform.position = samExitPosition.position;
            animator.SetBool("Moving", false);
            sam.SetActive(false);

            dialogueRunner.StartDialogue("GregHelps");
            yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);

        }


        player.inCutscene = false;
    }

    public void removeSpeaker()
    {
        Destroy(speaker);
    }


    public IEnumerator LucaToBush()
    {
        player.inCutscene = true;

        Transform lucaTransform = luca.transform;
        Animator animator = luca.GetComponent<Animator>();
        SpriteRenderer sprite = luca.GetComponent<SpriteRenderer>();

        sprite.flipX = lucaBushPosition.position.x < lucaTransform.position.x;
        animator.SetBool("Moving", true);

        while (Vector2.Distance(lucaTransform.position,
            lucaBushPosition.position) > 0.05f)
        {
            lucaTransform.position = Vector2.MoveTowards(
                lucaTransform.position,
                lucaBushPosition.position,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        lucaTransform.position = lucaBushPosition.position;
        animator.SetBool("Moving", false);

        player.inCutscene = false;
    }


    public IEnumerator LucaReturns()
    {
        Transform lucaTransform = luca.transform;
        Animator animator = luca.GetComponent<Animator>();
        SpriteRenderer sprite = luca.GetComponent<SpriteRenderer>();

        sprite.flipX = lucaStartPosition.position.x < lucaTransform.position.x;
        animator.SetBool("Moving", true);

        while (Vector2.Distance(lucaTransform.position,
            lucaStartPosition.position) > 0.05f)
        {
            lucaTransform.position = Vector2.MoveTowards(
                lucaTransform.position,
                lucaStartPosition.position,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        lucaTransform.position = lucaStartPosition.position;
        animator.SetBool("Moving", false);
    }


    public void removeSpikeballNet()
    {
        manager.SetFlag("hasSpikeballNet", true);
        spikeballNet.SetActive(false);
    }

    private void Place(GameObject actor, Transform point, bool visible)
    {
        actor.transform.position = new Vector3(point.position.x, point.position.y, actor.transform.position.z);
        actor.SetActive(visible);
    }

    // Set the existing Interactable's node without depending on its field name at compile time.
    private void SetAfternoonNode(GameObject actor, string node)
    {
        InteractionScript interaction =
            actor.GetComponentInChildren<InteractionScript>(true);

        if (interaction != null)
        {
            interaction.dialogueNode = node;
        }
        else
        {
            Debug.LogError("No InteractionScript found on " + actor.name);
        }
    }

    private void SetupCreekingAfternoon()
    {
        SetAfternoonNode(luca, "LucaAfternoon");
        SetAfternoonNode(sam, "SamAfternoonCreeking");
        SetAfternoonNode(peter, "PeterAfternoonCreeking");
        SetAfternoonNode(luke, "LukeAfternoonCreeking");
        SetAfternoonNode(coffeeGirl, "CoffeeGirlAfternoon");
        InteractionScript willieInteraction =
    willie.GetComponentInChildren<InteractionScript>(true);

        if (willieInteraction != null)
            willieInteraction.dialogueNode = "";

        Place(luca, lucaAfternoonPosition, !manager.GetBool("lucaOfficeHours"));
        Place(sam, samAfternoonPosition, manager.GetBool("samCreeking"));
        Place(peter, peterAfternoonPosition, manager.GetBool("peterCreeking"));
        Place(luke, lukeAfternoonPosition, manager.GetBool("lukeCreeking"));
        Place(coffeeGirl, coffeeGirlSpawnPosition, false);
        Place(spikeballNet, afternoonSpikeballPosition, manager.GetBool("hasSpikeballNet"));
        spikeball.transform.position = afternoonSpikeballPosition.position + Vector3.right * .5f;
        spikeball.SetActive(manager.GetBool("hasSpikeball"));

        if (manager.GetBool("lucaOfficeHours") &&
    (manager.GetBool("samCreeking") ||
     manager.GetBool("peterCreeking") ||
     manager.GetBool("lukeCreeking")))
        {
            StartCoroutine(OfficeHoursEncounter());
        }
    }

    private IEnumerator MoveActor(GameObject actor, Vector3 destination)
    {
        if (!actor.activeInHierarchy) yield break;
        destination.z = actor.transform.position.z;
        Animator anim = actor.GetComponent<Animator>();
        SpriteRenderer sprite = actor.GetComponent<SpriteRenderer>();
        if (anim != null) anim.SetBool(actor == player.gameObject ? "isMoving" : "Moving", true);
        if (sprite != null && Mathf.Abs(destination.x - actor.transform.position.x) > .01f)
            sprite.flipX = destination.x < actor.transform.position.x;
        while (Vector3.Distance(actor.transform.position, destination) > .05f)
        {
            actor.transform.position = Vector3.MoveTowards(actor.transform.position, destination, Mathf.Max(.1f, moveSpeed) * Time.deltaTime);
            yield return null;
        }
        actor.transform.position = destination;
        if (anim != null) anim.SetBool(actor == player.gameObject ? "isMoving" : "Moving", false);
    }

    public IEnumerator BeginProposal()
    {
        player.inCutscene = true;
        coffeeGirl.SetActive(true);
        yield return MoveActor(coffeeGirl, coffeeGirlProposalPosition.position);
    }

    public IEnumerator LucaEscape()
    {
        yield return MoveActor(luca, lucaEscapePosition.position);
        luca.SetActive(false);
        if ((bool) GameManagerScript.instance.flags["lucaKnowsCreeking"])
        {
            PlayerPrefs.SetInt("separateLucaLukeLunch", 1);
        }
        else if (!(bool) GameManagerScript.instance.flags["samCreeking"])
        {
            PlayerPrefs.SetInt("forgotTellSamCreeking", 1);
        }
    }

    private IEnumerator Fade(float target)
    {
        if (fadeOverlay == null) { Debug.LogError("Assign Fade Overlay on GameManager."); yield break; }
        float initial = fadeOverlay.alpha;
        float elapsed = 0;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeOverlay.alpha = Mathf.Lerp(initial, target, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }
        fadeOverlay.alpha = target;
    }

    public IEnumerator GoCreek(int outcome)
    {
        player.inCutscene = true;
        GameObject[] group = { player.gameObject, luca, coffeeGirl, sam, peter, luke };
        foreach (GameObject actor in group)
            if (actor.activeInHierarchy) LockActor(actor);


        // Determine who is being creeked
        GameObject victim = outcome == 0 ? luca : player.gameObject;

        GameObject[] carriers =
        {
            outcome == 0 ? player.gameObject : coffeeGirl,sam,peter,luke};

        Transform[] markers = {creekPlayerPosition, creekSamPosition, creekPeterPosition,  creekLukePosition};

        Vector3 center = victim.transform.position;
        Vector3[] offsets = new Vector3[4];

        int gathering = 0;

        // Gather around the victim
        for (int i = 0; i < carriers.Length; i++)
        {
            if (!carriers[i].activeInHierarchy)
                continue;

            offsets[i] = markers[i].position -
                creekLucaPosition.position;

            offsets[i].z = 0;

            gathering++;

            StartCoroutine(WalkToExit(
                carriers[i],
                center + offsets[i],
                () => gathering--));
        }

        yield return new WaitUntil(() => gathering == 0);

        // Lift the victim
        SetMoving(victim, false);
        yield return RotateActor(victim, carryAngle);
        RaiseSprite(victim);

        Vector3 destination = creekEntrancePosition.position;
        destination.z = center.z;

        int following = 0;

        // Coffee Girl follows when Luca is being carried
        if (outcome == 0)
        {
            Vector3 coffeeOffset =
                creekCoffeeGirlPosition.position -
                creekLucaPosition.position;

            coffeeOffset.z = 0;

            following++;

            StartCoroutine(WalkToExit(
                coffeeGirl,
                destination + coffeeOffset,
                () => following--));
        }

        // Start walking animations
        foreach (GameObject carrier in carriers)
        {
            if (carrier.activeInHierarchy)
                SetMoving(carrier, true);
        }

        // Carry the victim toward the creek
        while (Vector3.Distance(center, destination) > .02f)
        {
            center = Vector3.MoveTowards(
                center,
                destination,
                Mathf.Max(.1f, carrySpeed) * Time.deltaTime);

            SetXY(victim, center);

            for (int i = 0; i < carriers.Length; i++)
            {
                if (carriers[i].activeInHierarchy)
                    SetXY(carriers[i], center + offsets[i]);
            }

            yield return null;
        }

        foreach (GameObject carrier in carriers)
        {
            if (carrier.activeInHierarchy)
                SetMoving(carrier, false);
        }

        yield return new WaitUntil(() => following == 0);

        yield return Fade(1);

        yield return Fade(1);
        creekArea.SetActive(true);

        // Scale characters
        player.transform.localScale *= creekCharacterScale;
        luca.transform.localScale *= creekCharacterScale;
        coffeeGirl.transform.localScale *= creekCharacterScale * 1.1f;
        sam.transform.localScale *= creekCharacterScale;
        peter.transform.localScale *= creekCharacterScale;
        luke.transform.localScale *= creekCharacterScale;

        // Position characters
        Place(player.gameObject, creekPlayerPosition, true);
        Place(luca, creekLucaPosition, outcome == 0);
        Place(coffeeGirl, creekCoffeeGirlPosition, outcome != 2);
        Place(sam, creekSamPosition, manager.GetBool("samCreeking"));
        Place(peter, creekPeterPosition, manager.GetBool("peterCreeking"));
        Place(luke, creekLukePosition, manager.GetBool("lukeCreeking"));

        // Set facing directions
        coffeeGirl.GetComponent<SpriteRenderer>().flipX = false;
        luca.GetComponent<SpriteRenderer>().flipX = true;


        if (outcome != 0)
        {
            Place(player.gameObject, creekLucaPosition, true);

            if (coffeeGirl.activeInHierarchy)
            {
                Place(coffeeGirl, creekPlayerPosition, true);
            }
        }

        victim.transform.rotation = Quaternion.Euler(0, 0, carryAngle);

        // If Willie is blocking the bridge, shift everyone left
        if (!manager.GetBool("skipperDead") && outcome != 1)
        {
            Vector3 offset = creekBlockedPosition.position - creekLucaPosition.position;

            offset.z = 0;

            GameObject[] blockedGroup ={ player.gameObject, luca, coffeeGirl, sam, peter,  luke
        };

            foreach (GameObject actor in blockedGroup)
            {
                if (actor.activeInHierarchy)
                    actor.transform.position += offset;
            }

            if (coffeeGirl.activeInHierarchy)
            {
                coffeeGirl.transform.position =
                    creekBlockedCoffeeGirlPosition.position;
            }
        }

        if (outcome == 1)
        {
            willie.SetActive(false);
        }

        // Disable Quad follow/clamping and use a dedicated creek camera.
        cameraScript.enabled = false;
        Camera quadCamera = cameraScript.GetComponent<Camera>();
        if (quadCamera == null) quadCamera = Camera.main;
        if (quadCamera != null) quadCamera.enabled = false;
        creekCamera.gameObject.SetActive(true);
        creekCamera.enabled = true;
        yield return null;
        yield return Fade(0);
    }

    private IEnumerator WalkToExit(GameObject actor, Vector3 point, System.Action finished)
    {
        yield return MoveActor(actor, point);
        finished();
    }

    private void LockActor(GameObject actor)
    {
        foreach (Collider2D collider in actor.GetComponentsInChildren<Collider2D>())
            collider.enabled = false;
        Rigidbody2D body = actor.GetComponent<Rigidbody2D>();
        if (body != null) { body.linearVelocity = Vector2.zero; body.simulated = false; }
    }

    private void SetXY(GameObject actor, Vector3 position)
    {
        position.z = actor.transform.position.z;
        actor.transform.position = position;
    }

    private void SetMoving(GameObject actor, bool moving)
    {
        Animator anim = actor.GetComponent<Animator>();
        if (anim != null) anim.SetBool(actor == player.gameObject ? "isMoving" : "Moving", moving);
    }

    private void RaiseSprite(GameObject actor)
    {
        SpriteRenderer sprite = actor.GetComponent<SpriteRenderer>();
        if (sprite != null) sprite.sortingOrder += carrySortingBoost;
    }

    private IEnumerator RotateActor(GameObject actor, float angle)
    {
        Quaternion start = actor.transform.rotation;
        Quaternion end = Quaternion.Euler(0, 0, angle);
        float elapsed = 0;
        while (elapsed < .25f)
        {
            elapsed += Time.deltaTime;
            actor.transform.rotation = Quaternion.Slerp(start, end, Mathf.Clamp01(elapsed / .25f));
            yield return null;
        }
        actor.transform.rotation = end;
    }


    private IEnumerator Toss(GameObject actor)
    {
        LockActor(actor);
        SetMoving(actor, false);

        if (actor != luca)
            RaiseSprite(actor);

        yield return RotateActor(actor, carryAngle);

        Vector3 start = actor.transform.position;
        Vector3 end = creekWaterPosition.position;
        end.z = start.z;

        Vector3 direction = (end - start).normalized;
        float elapsed = 0;

        // Swing back and forth twice
        while (elapsed < 1.2f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / 1.2f);

            actor.transform.position = start + direction *
                Mathf.Sin(t * Mathf.PI * 4f) * swingDistance;

            yield return null;
        }

        // Render in front of the fence
        SpriteRenderer sr = actor.GetComponent<SpriteRenderer>();
        sr.sortingLayerName = "Forground";

        // Throw while remaining sideways
        elapsed = 0;

        while (elapsed < .65f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / .65f);

            actor.transform.position =
                Vector3.Lerp(start, end, t) +
                Vector3.up * Mathf.Sin(t * Mathf.PI) * 1.2f;

            yield return null;
        }

        actor.transform.position = end;

        // Create splash upon hitting the water
        if (splashPrefab != null)
        {
            GameObject splash = Instantiate(
                splashPrefab, end, Quaternion.identity);

            Destroy(splash, 3f);
        }

        // Remain sideways in the water
        yield return new WaitForSeconds(1f);

        // Only Luca and Coffee Girl stand back up
        if (actor != player.gameObject)
        {
            yield return RotateActor(actor, 0f);
        }
    }

    public IEnumerator FailedLift()
    {
        player.inCutscene = true;

        GameObject[] carriers =
        {
        player.gameObject, sam, peter, luke
    };

        Transform[] markers =
        {
        creekPlayerPosition,
        creekSamPosition,
        creekPeterPosition,
        creekLukePosition
    };

        Vector3 center = luca.transform.position;
        int gathering = 0;

        LockActor(luca);

        // Everyone available runs over to Luca
        for (int i = 0; i < carriers.Length; i++)
        {
            if (!carriers[i].activeInHierarchy)
                continue;

            LockActor(carriers[i]);

            Vector3 offset = markers[i].position -
                creekLucaPosition.position;

            offset.z = 0;

            gathering++;

            StartCoroutine(WalkToExit(
                carriers[i],
                center + offset,
                () => gathering--));
        }

        yield return new WaitUntil(() => gathering == 0);

        // Attempt to lift Luca
        SetMoving(luca, false);

        yield return RotateActor(luca, carryAngle * .4f);
        yield return new WaitForSeconds(.2f);
        yield return RotateActor(luca, 0f);

        yield return new WaitForSeconds(.3f);
    }


    private IEnumerator OfficeHoursEncounter()
    {
        player.inCutscene = true;
        LockActor(player.gameObject);
        SetMoving(player.gameObject, false);

        GameObject[] helpers = { sam, peter, luke };

        Vector3[] offsets =
        {
            new Vector3(-1.2f, -.5f, 0),
            new Vector3(0, -1.2f, 0),
            new Vector3(1.2f, -.5f, 0)
        };

        Vector3 center = player.transform.position;
        int gathering = 0;

        // Give the player a moment to enter the Quad
        yield return new WaitForSeconds(.5f);

        for (int i = 0; i < helpers.Length; i++)
        {
            if (!helpers[i].activeInHierarchy)
                continue;

            LockActor(helpers[i]);

            gathering++;

            StartCoroutine(WalkToExit(
                helpers[i],
                center + offsets[i],
                () => gathering--));
        }

        yield return new WaitUntil(() => gathering == 0);

        dialogueRunner.StartDialogue("LucaMissing");
    }


    public IEnumerator FinishCreeking()
    {
        player.inCutscene = true;

        yield return new WaitForSeconds(1f);
        yield return Fade(1);

        manager.NextPeriod();
        manager.ChangeScene("HallAfternoon");
    }

    public IEnumerator WillieGather()
    {
        player.inCutscene = true;
        if (manager.GetBool("LucaGot") && manager.GetBool("LukeGot") && manager.GetBool("SamGot"))
        {
            dialogueRunner.StartDialogue("WillieConfrontAll");
        }
        else if (!manager.GetBool("LucaGot") && !manager.GetBool("LukeGot") && !manager.GetBool("SamGot"))
        {
            dialogueRunner.StartDialogue("WillieConfrontMissingAll");
        }
        else if ((!manager.GetBool("LucaGot") && !manager.GetBool("LukeGot")) || (!manager.GetBool("SamGot") && !manager.GetBool("LukeGot")) || (!manager.GetBool("LucaGot") && !manager.GetBool("SamGot")))
        {
            dialogueRunner.StartDialogue("WillieConfrontMissing2");
        }
        else if (!manager.GetBool("LucaGot"))
        {
            dialogueRunner.StartDialogue("WillieConfrontMissingLuca");
        }
        else if (!manager.GetBool("SamGot"))
        {
            dialogueRunner.StartDialogue("WillieConfrontMissingSam");
        }
        else if (!manager.GetBool("LukeGot"))
        {
            dialogueRunner.StartDialogue("WillieConfrontMissingLuke");
        }
        yield return new WaitForSeconds(1f);
    }

    private void DenSetup()
    {
        player.transform.position = playerDenPosition.position;
        peter.transform.position = peterDenPosition.position;
        sam.transform.position = samDenPosition.position;
        luke.transform.position = lukeDenPosition.position;
        luca.transform.position = lucaDenPosition.position;

        player.transform.localScale *= denCharacterScale;
        luca.transform.localScale *= denCharacterScale;
        sam.transform.localScale *= denCharacterScale;
        peter.transform.localScale *= denCharacterScale;
        luke.transform.localScale *= denCharacterScale;

        // Flip all characters horizontally
        player.GetComponent<SpriteRenderer>().flipX = false;
        peter.GetComponent<SpriteRenderer>().flipX = false;
        sam.GetComponent<SpriteRenderer>().flipX = true;
        luke.GetComponent<SpriteRenderer>().flipX = false;
        luca.GetComponent<SpriteRenderer>().flipX = true;

        cameraScript.enabled = false;
        Camera quadCamera = cameraScript.GetComponent<Camera>();
        if (quadCamera == null) quadCamera = Camera.main;
        if (quadCamera != null) quadCamera.enabled = false;
        denCamera.gameObject.SetActive(true);
        denCamera.enabled = true;
    }

    public IEnumerator WillieConfrontSetOff()
    {
        yield return new WaitForSeconds(1f);

        yield return Fade(1);

        DenSetup();

        yield return Fade(0);

        dialogueRunner.StartDialogue("OutsideWillieDen");

        yield return null;


    }

    public IEnumerator ThrowLuca() { yield return Toss(luca); }
    public IEnumerator ThrowCoffeeGirl() { yield return Toss(coffeeGirl); }
    public IEnumerator ThrowPlayer() { yield return Toss(player.gameObject); }
}
