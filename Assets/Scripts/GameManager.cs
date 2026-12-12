using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Yarn.Unity;

using static GameManagerScript;
public class GameManagerScript : MonoBehaviour
{
    //Variables for functionality and game design 
    public static GameManagerScript instance;
    public PlayerScript player;
    public enum TimePeriod
    {
        Morning, Class, Chapel, Lunch, Afternoon, EndOfDay
    }
    //public int maxActions;
    public int actionsRemaining;
    public TimePeriod currentPeriod = TimePeriod.Morning;
    private ClassCutsceneScript classCutscenes;
    private QuadCutsceneScript quadCutscenes;
    private HallCutsceneScript hallCutscenes;
    private LunchCutsceneScript lunchCutscenes;
    private HallEndOfDayCutsceneScript hallEndOfDayCutscenes;
    private DialogueRunner dialogueRunner;

    public GameObject gameOver;
    public TMP_Text reason;
    private PeriodCheckpoint checkpoint;

    public GameObject pause;
    public GameObject hints;

    AudioSource aSource;
    public AudioClip actionSound;

    private bool paused = false;
    private bool eventRunning = false;
    private bool checkpointPending = false;
    private bool restartingPeriod = false;

    public string previousScene = "";

    //variables for flags, items, etc that change throughout the game
    public GameObject paper;
    //flags in dictionary for organization
    public Dictionary<string, object> flags = new Dictionary<string, object>
    {
        { "hasChapelPass", false }, //should be false
        { "PhotoLeft", false },
        { "PhotoRight", false }, //f
        { "hasPaper", 0 },
        { "teacherDistracted", false },
        { "teacherDistractedAt", -1 },
        { "teacherSeesPlayer", true },
        { "scheduledMeeting", false }, //should be false
        { "friendedLuke", false }, //should be false 
        { "guyhasLunch", false },
        { "starving", true },
        { "peterCredit", false }, //should be false 
        { "hasEvidence", false }, //should be false
        { "profRan", false },
        { "willieSeenEvidence", false }, //should be false

        { "lukePath", false }, //should be false
        { "willieInChapel", false }, //should be false
        { "skipperDead",false},
        { "currentCredits", 0 },
        { "lukeHasPaper", false }, //should be false
        { "samBus", false }, //should be false
        { "lucaSamBus", false }, //should be false
        { "posters", false }, //should be false
        { "handedPosters", false }, //should be false
        { "failedPosters", false }, //should be false
        { "postersHung", false }, //should be false
        { "samGettingBall", -1 },
        { "speakerStolen",false },
        { "lukeHasSpeaker", false }, //should be false
        { "gingerBicker", false }, //should be false
        { "activeFight", false }, //f
        { "samSpeakerBack", false }, //should be false
        { "samKnockedOut", false }, //should be false
        { "hasMilk", false }, //should be false

        { "lucaPath", false },
        { "creekingPlan", false }, //should be false
        { "coffeeGirlInvited", false }, //should be false
        { "lucaKnowsQuad", false }, //should be false
        { "lucaOfficeHours", true }, //should be true 
        { "lukeCreeking", false }, //f
        { "spikeballPlan", false }, //f
        { "hasSpikeballNet", false }, //f
        { "hasSpikeball", false }, //f
        { "samCreeking", false }, //f
        { "peterCreeking", false }, //f
        { "hasTowel", false }, //f
        { "lucaKnowsCreeking", false }, //f
        { "creekingComplete", false },

        { "gatheringPeople", false}, //f
        { "SamGot", false}, //f
        { "LucaGot", false }, //f
        { "LukeGot", false }, //f
        { "bossDefeated", false } //f

    };

    public bool restartAtFinalDen = false;
    public string bossScene = "BossFight";
    public bool inBossFight = false;

    public CanvasGroup fadeOverlay;
    public float fadeDuration = .7f;

    private bool transitioning = false;

    private void Start()
    {
        if (PlayerPrefs.GetInt("usingChapelPass", 0) == 1)
        {
            SetFlag("hasChapelPass", true);
        }
        if (PlayerPrefs.GetInt("usingPhotoLeft", 0) == 1)
        {
            SetFlag("PhotoLeft", true);
        }
        if (PlayerPrefs.GetInt("usingPhotoRight", 0) == 1)
        {
            SetFlag("PhotoRight", true);
        }
    }

    public void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame && !paused)
        {
            Pause();
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame && paused)
        {
            if (hints.activeSelf)
            {
                UnshowHints();
            }
            else
            {
                UnPause();
            }
        }
    }

    public void ShowHints()
    {
        pause.SetActive(false);
        hints.SetActive(true);
    }

    public void UnshowHints()
    {
        hints.SetActive(false);
        pause.SetActive(true);
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        aSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Flag helpers
    public bool GetBool(string key)
    {
        return flags.TryGetValue(key, out object value) && value is bool b && b;
    }

    public int GetInt(string key)
    {
        return flags.TryGetValue(key, out object value) && value is int i ? i : 0;
    }

    public void SetFlag(string key, object value)
    {
        flags[key] = value;

        if (key == "PhotoRight" || key == "PhotoLeft" || key == "hasChapelPass")
        {
            Debug.Log($"Flag {key} set to {value}");
            SaveUnlocks();
        }
    }

    //Grab neccisary elements on a scene load, gives yarn spinner methods and vars to use
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //inBossFight = scene.name == bossScene;
        GameObject gameUI = GameObject.Find("GameUI");

        fadeOverlay = null;

        if (gameUI != null)
        {
            Transform overlay = gameUI.transform.Find("FadeOverlay");

            if (overlay != null)
            {
                fadeOverlay = overlay.GetComponent<CanvasGroup>();
            }
        }

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = transitioning ? 1f : 0f;
        }

        if (inBossFight)
        {
            player = null;
            dialogueRunner = null;
            aSource.Stop();
            classCutscenes = null;
            quadCutscenes = null;
            hallCutscenes = null;
            lunchCutscenes = null;
            hallEndOfDayCutscenes = null;

            return;
        }

        if (aSource != null && !aSource.isPlaying)
        {
            aSource.Play();
        }

        if (FindFirstObjectByType<DialogueRunner>() != null)
        {
            dialogueRunner = FindFirstObjectByType<DialogueRunner>();
            dialogueRunner.AddCommandHandler<string>("changeScene", ChangeScene);
            dialogueRunner.AddCommandHandler("nextPeriod", NextPeriod);
            dialogueRunner.AddFunction<string, bool>("isPeriod", IsPeriod);
            dialogueRunner.AddCommandHandler("useAction", UseAction);
            dialogueRunner.AddFunction("hasActions", HasActions);
            dialogueRunner.AddFunction("numActions", NumActions);
            dialogueRunner.AddFunction<string, bool>("getBool", GetBool);
            dialogueRunner.AddFunction<string, int>("getInt", GetInt);
            dialogueRunner.AddCommandHandler<string, bool>("setBool", (key, value) => SetFlag(key, value));
            dialogueRunner.AddCommandHandler<string, int>("setInt", (key, value) => SetFlag(key, value));
            dialogueRunner.AddCommandHandler("PaperTook", takenPaper);
            dialogueRunner.AddCommandHandler("PaperCrumpleTook", takenPaperCrumple);
            dialogueRunner.AddCommandHandler<string>("gameOver", GameOver);
            dialogueRunner.AddCommandHandler("GotCredit", GotCredit);
            dialogueRunner.AddCommandHandler("EndWillieDeath", EndWillieDeath);
            dialogueRunner.AddCommandHandler("EndOfDayComplete", EndOfDayComplete);
            dialogueRunner.AddCommandHandler("WillieDeath", WillieDeath);

        }


        if (FindFirstObjectByType<ClassCutsceneScript>() != null)
            classCutscenes = FindFirstObjectByType<ClassCutsceneScript>();

        if (FindFirstObjectByType<PlayerScript>() != null)
            player = FindFirstObjectByType<PlayerScript>();

        if (FindFirstObjectByType<QuadCutsceneScript>() != null)
            quadCutscenes = FindFirstObjectByType<QuadCutsceneScript>();

        if (FindFirstObjectByType<HallCutsceneScript>() != null)
            hallCutscenes = FindFirstObjectByType<HallCutsceneScript>();

        if (FindFirstObjectByType<LunchCutsceneScript>() != null)
            lunchCutscenes = FindFirstObjectByType<LunchCutsceneScript>();

        if (FindFirstObjectByType<HallEndOfDayCutsceneScript>() != null)
            hallEndOfDayCutscenes = FindFirstObjectByType<HallEndOfDayCutsceneScript>();




        if (restartingPeriod)
        {
            restartingPeriod = false;
        }

        // Save when entering the first scene of a new period
        else if (checkpointPending || scene.name == "Willie'sDen")
        {
            SavePeriodCheckpoint();
            checkpointPending = false;
        }
        // Create the initial Morning checkpoint
        else if (checkpoint == null)
        {
            SavePeriodCheckpoint();
        }

        EventChecks();

    }


    public void ChangeScene(string sceneName)
    {
        if (transitioning)
            return;

        previousScene = SceneManager.GetActiveScene().name;

        if (sceneName == bossScene)
        {
            StopAllCoroutines();
            eventRunning = false;
            inBossFight = true;
        }

        StartCoroutine(SceneTransition(sceneName));
    }

    private IEnumerator SceneTransition(string sceneName)
    {
        transitioning = true;

        if (player != null)
        {
            player.inCutscene = true;
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            player.GetComponent<Animator>().SetBool("isMoving", false);
        }

        yield return Fade(1f);

        yield return SceneManager.LoadSceneAsync(sceneName);

        yield return Fade(0f);

        transitioning = false;

    }

    private IEnumerator Fade(float target)
    {
        if (fadeOverlay == null)
            yield break;

        float start = fadeOverlay.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            if (fadeOverlay == null)
                yield break;

            elapsed += Time.unscaledDeltaTime;
            fadeOverlay.alpha = Mathf.Lerp(start, target, Mathf.Clamp01(elapsed / fadeDuration));

            yield return null;
        }

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = target;
        }
    }


    public void NextPeriod()
    {
        if (currentPeriod < TimePeriod.EndOfDay)
        {
            currentPeriod++;
            actionsRemaining = 4;


            if (currentPeriod == TimePeriod.Lunch || currentPeriod == TimePeriod.Afternoon)
            {
                actionsRemaining = 5;
            }

            checkpointPending = true;
        }

    }

    public void UseAction()
    {
        if (actionsRemaining <= 0)
            return;

        actionsRemaining--;

        Debug.Log("Actions Remaining: " + actionsRemaining);

        if (actionsRemaining == 0)
        {
            StartCoroutine(WaitForEvent(TimeChanges()));
        }

        aSource.PlayOneShot(actionSound);

        EventChecks();
    }

    //conditions throughout the game that cause events to happen. Method is called at beginning of a scene or after an action was used
    private void EventChecks()
    {

        if (inBossFight)
            return;

        if (currentPeriod > TimePeriod.Class)
        {
            PlayerPrefs.SetInt("hasExitedClassroom", 1);
            if ((bool) flags["lukePath"])
            {
                PlayerPrefs.SetInt("notEnoughProfDistraction", 1);
            }
        }

        if ((bool) flags["lucaPath"])
        {
            PlayerPrefs.SetInt("talkToCoffeeGirl", 1);
        }

        if ((bool) flags["lukePath"] && currentPeriod == TimePeriod.Afternoon && !(bool) flags["samKnockedOut"])
        {
            PlayerPrefs.SetInt("needToDistractSam", 1);
        }

        if (currentPeriod > TimePeriod.Lunch)
        {
            PlayerPrefs.SetInt("noCreditLeftGingerKilled", 1);
        }

        if (currentPeriod == TimePeriod.EndOfDay)
        {
            PlayerPrefs.SetInt("cantFindWillie", 1);
        }

        if (currentPeriod == TimePeriod.Morning && actionsRemaining == 4)
        {
            StartCoroutine(WaitForEvent(hallCutscenes.SamHello()));
        }


        if (currentPeriod == TimePeriod.Class && actionsRemaining == 3)
        {
            StartCoroutine(WaitForEvent(classCutscenes.CharacterEnters(classCutscenes.luca, classCutscenes.lucaPath, "LucaLate", true)));

        }

        if (currentPeriod == TimePeriod.Class && actionsRemaining == 2)
        {
            StartCoroutine(WaitForEvent(classCutscenes.CharacterEnters(classCutscenes.sam, classCutscenes.samPath, "SamLate", !GetBool("teacherSeesPlayer"))));
        }

        if (currentPeriod == TimePeriod.Class && GetBool("teacherDistracted") && actionsRemaining < GetInt("teacherDistractedAt"))
        {
            StartCoroutine(WaitForEvent(classCutscenes.TeacherReturns()));
        }

        if (currentPeriod == TimePeriod.Chapel && !GetBool("hasChapelPass") && actionsRemaining == 3 && SceneManager.GetActiveScene().name == "Quad")
        {
            StartCoroutine(WaitForEvent(WillieDeath()));
        }

        if (currentPeriod == TimePeriod.Lunch && actionsRemaining == 5 && !GetBool("hasChapelPass"))
        {
            dialogueRunner.StartDialogue("EnterLunch");
        }

        if (currentPeriod == TimePeriod.Lunch && actionsRemaining == 4)
        {
            StartCoroutine(WaitForEvent(lunchCutscenes.CharacterGotHisFood()));
            SetFlag("guyhasLunch", true);
        }

        if (currentPeriod == TimePeriod.Lunch && actionsRemaining == 0 && GetBool("starving"))
        {
            StartCoroutine(WaitForEvent(Starve()));
        }

        if (currentPeriod == TimePeriod.Afternoon && !GetBool("hasChapelPass") && GetBool("peterCredit") && SceneManager.GetActiveScene().name == "Quad" && actionsRemaining == 5)
        {
            StartCoroutine(WaitForEvent(quadCutscenes.PeterCreditCutscene()));
        }

        if (currentPeriod == TimePeriod.Afternoon && GetBool("willieSeenEvidence") && SceneManager.GetActiveScene().name == "Quad" && !GetBool("willieInChapel"))
        {
            StartCoroutine(WaitForEvent(quadCutscenes.WillieToChapel()));
            SetFlag("willieInChapel", true);
        }


        if (currentPeriod == TimePeriod.EndOfDay && actionsRemaining == 4 && hallEndOfDayCutscenes != null && !GetBool("bossDefeated"))
        {
            if (GetBool("creekingComplete"))
            {
                StartCoroutine(WaitForEvent(hallEndOfDayCutscenes.EndOfDayComplete()));
            }
            else if (!GetBool("hasChapelPass"))
            {
                StartCoroutine(WaitForEvent(hallEndOfDayCutscenes.SamHello()));
            }
            else if (GetBool("samKnockedOut"))
            {
                SetFlag("PhotoLeft", true);

                StartCoroutine(WaitForEvent(hallEndOfDayCutscenes.EndOfDayComplete()));
            }
            else
            {
                StartCoroutine(WaitForEvent(hallEndOfDayCutscenes.EndOfDayComplete()));
            }
    
            SaveUnlocks(); 
            

        }


        if (currentPeriod == TimePeriod.Chapel && GetBool("postersHung") && actionsRemaining == 4)
        {
            StartCoroutine(WaitForEvent(quadCutscenes.LukePartyQuad()));
        }

        if (currentPeriod == TimePeriod.Chapel && GetBool("samGettingBall") && actionsRemaining < GetInt("samGettingBallAt") && !GetBool("hasSpikeball"))
        {
            StartCoroutine(WaitForEvent(quadCutscenes.SamReturns()));
        }

        if (currentPeriod == TimePeriod.Lunch && GetBool("postersHung") && GetBool("lukeHasSpeaker") && GetBool("hasChapelPass") && actionsRemaining == 5)
        {
            StartCoroutine(WaitForEvent(lunchCutscenes.LukeLunchChat()));
        }

        if (currentPeriod == TimePeriod.Lunch && GetBool("samSpeakerBack") && !GetBool("samKnockedOut") && !GetBool("hasMilk"))
        {
            StartCoroutine(WaitForEvent(lunchCutscenes.SamSpeakerBack()));
        }

        if (currentPeriod == TimePeriod.Lunch && GetBool("gingerBicker") && !GetBool("hasMilk"))
        {
            SetFlag("gingerBicker", false);
            StartCoroutine(WaitForEvent(lunchCutscenes.GingerBicker()));
        }

        if (currentPeriod == TimePeriod.Afternoon && SceneManager.GetActiveScene().name == "Ketrec")
        {
            dialogueRunner.StartDialogue("LukeHappyWithParty");
        }

        if (currentPeriod == TimePeriod.Chapel && GetBool("gatheringPeople"))
        {
            StartCoroutine(WaitForEvent(quadCutscenes.WillieGather()));
        }
        if (currentPeriod == TimePeriod.Lunch && actionsRemaining == 5 && GetBool("lucaPath"))
        {
            if (!GetBool("hasSpikeball") || !GetBool("hasSpikeballNet"))
            {
                dialogueRunner.StartDialogue("SpikeballFailed");
                return;
            }
        }


    }

    //waits for a current event to be finished before starting another
    private IEnumerator WaitForEvent(IEnumerator nextEvent)
    {
        // Wait until no other event, dialogue, or cutscene is running
        yield return new WaitUntil(() => !eventRunning && !dialogueRunner.IsDialogueRunning && !player.inCutscene);

        // Set true so the event that is waiting can then run with no interuptions 
        eventRunning = true;

        // Play the next event
        yield return nextEvent;

        // Wait for any dialogue 
        if (dialogueRunner != null)
        {
            yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
        }

        //set false so other events can start 
        eventRunning = false;
    }

    public bool IsPeriod(string period)
    {
        return currentPeriod.ToString() == period;
    }

    public bool HasActions()
    {
        return actionsRemaining > 0;
    }

    public int NumActions()
    {
        return actionsRemaining;
    }

    public void takenPaper()
    {
        Destroy(paper);
        SetFlag("hasPaper", 1);
        //Debug.Log(GetInt("hasPaper"));
    }

    public void takenPaperCrumple()
    {
        Destroy(paper);
        SetFlag("hasPaper", 2);
        //Debug.Log(GetInt("hasPaper"));
    }

    public void GotCredit()
    {
        SetFlag("currentCredits", GetInt("currentCredits") + 1);
    }


    public void BossFightLost()
    {
        PlayerPrefs.SetInt("diedDuringBossFight", 1);
        GameOver("You couldn't defeat Willie!");
    }

    public void BossFightWon()
    {
        SetFlag("bossDefeated", true);

        Time.timeScale = 1f;
        paused = false;

        restartAtFinalDen = true;

        aSource.Play(); 

        ChangeScene(previousScene);
    }


    public void GameOver(string deathMessage)
    {
        reason.text = deathMessage;
        gameOver.SetActive(true);
        Time.timeScale = 0f;

        if ((bool) flags["lukePath"] && currentPeriod == TimePeriod.Class)
        {
            PlayerPrefs.SetInt("notEnoughProfDistraction", 1);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        Destroy(gameObject);

        // Clear the singleton reference
        instance = null;

        SceneManager.LoadScene("Hall");
    }

    //public void RestartRoom()
    //{

    //    // Stop the current dialogue before destroying the scene
    //    if (dialogueRunner != null && dialogueRunner.IsDialogueRunning)
    //    {
    //        dialogueRunner.Stop();
    //    }

    //    // Stop all active cutscenes and events
    //    StopAllCoroutines();
    //    eventRunning = false;

    //    // Reload the current room
    //    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    //}

    //If specific events happen at a time change put conditions here
    private IEnumerator TimeChanges()
    {
        if (currentPeriod == TimePeriod.Class)
        {
            dialogueRunner.StartDialogue("ClassOver");

            yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
        }
        else if (currentPeriod == TimePeriod.Lunch && GetBool("starving") == false)
        {
            if (GetBool("hasMilk"))
            {
                dialogueRunner.StartDialogue("LunchOverToParty");

                yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
            }
            else
            {
                dialogueRunner.StartDialogue("LunchOver");

                yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
            }
        }
        else if (currentPeriod == TimePeriod.Chapel)
        {
            dialogueRunner.StartDialogue("ChapelOver");

            yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
        }
        else if (currentPeriod == TimePeriod.Afternoon)
        {
            dialogueRunner.StartDialogue("EndOfDay");

            yield return new WaitUntil(() => !dialogueRunner.IsDialogueRunning);
        }
    }

    private IEnumerator WillieDeath()
    {

        yield return StartCoroutine(quadCutscenes.WillieDeath());

        if (GetBool("gatheringPeople"))
        {
            PlayerPrefs.SetInt("diedToWillieBefore", 1);
            GameOver("Willie attacked you due to lack of safety in numbers");
        }
        else
        {
            GameOver("Willie caught you skipping chapel!");
        }
    }
    private void EndWillieDeath()
    {
        StartCoroutine(WaitForEvent(EndWillieDeathCall()));
    }

    private IEnumerator EndWillieDeathCall()
    {
        yield return StartCoroutine(hallEndOfDayCutscenes.EndWillieDeath());
        GameOver("You didn't get your chapel credits in time...");
    }
    private void EndOfDayComplete()
    {
        StartCoroutine(WaitForEvent(EndOfDayCompleteCall()));
    }

    private IEnumerator EndOfDayCompleteCall()
    {
        SaveUnlocks();

        yield return StartCoroutine(hallEndOfDayCutscenes.EndOfDayComplete());
    }

    private IEnumerator Starve()
    {
        yield return StartCoroutine(lunchCutscenes.PunchWithoutLuke());

        GameOver("You forgot to eat lunch and starved to death!");
    }

    //Saves the current game state at the beginning of a time period
    public void SavePeriodCheckpoint()
    {
        checkpoint = new PeriodCheckpoint
        {
            startingScene = SceneManager.GetActiveScene().name,
            period = currentPeriod,
            actionsRemaining = actionsRemaining,

            //Make a copy of all flags so future changes do not affect the checkpoint
            flags = new Dictionary<string, object>(flags)
        };

        //Debug.Log("Checkpoint saved for " + currentPeriod + " in scene " + checkpoint.startingScene);
    }

    //restores the game to the last time SavePeriodCheckpoint was called 
    public void RestorePeriodCheckpoint()
    {
        if (checkpoint == null)
            return;

        currentPeriod = checkpoint.period;
        actionsRemaining = checkpoint.actionsRemaining;

        //Restore a copy of the saved flags without changing the checkpoint itself
        flags = new Dictionary<string, object>(checkpoint.flags);
    }

    //Restarts the current time period using the saved checkpoint
    public void RestartPeriod()
    {
        StopAllCoroutines();
        eventRunning = false;
        transitioning = false; 

        restartAtFinalDen = inBossFight;

        //checkpoint must exist
        if (checkpoint == null)
        {
            //Debug.LogWarning("No checkpoint available!");
            return;
        }

        if (dialogueRunner != null && dialogueRunner.IsDialogueRunning)
        {
            dialogueRunner.Stop();
        }

        Time.timeScale = 1f;

        // Hide the Game Over screen
        gameOver.SetActive(false);
        pause.SetActive(false);

        //checkpoint isn't overwritten on the reload
        restartingPeriod = true;

        RestorePeriodCheckpoint();

        SceneManager.LoadScene(checkpoint.startingScene);
    }

    public void BackToMainMenu()
    {
        if (GetBool("hasChapelPass"))
        {
            PlayerPrefs.SetInt("hasChapelPass", 1);
        }
        if (GetBool("PhotoLeft"))
        {
            PlayerPrefs.SetInt("PhotoLeft", 1);
        }
        if (GetBool("PhotoRight"))
        {
            PlayerPrefs.SetInt("PhotoRight", 1);
        }

        PlayerPrefs.Save();

        Time.timeScale = 1f;

        Destroy(gameObject);
        instance = null;

        SceneManager.LoadScene("MainMenu");
    }

    private void SaveUnlocks()
    {
        if (GetBool("hasChapelPass")) PlayerPrefs.SetInt("hasChapelPass", 1);
        if (GetBool("PhotoLeft")) PlayerPrefs.SetInt("PhotoLeft", 1);
        if (GetBool("PhotoRight")) PlayerPrefs.SetInt("PhotoRight", 1);
        PlayerPrefs.Save();
        Debug.Log($"Saved: pass={PlayerPrefs.GetInt("hasChapelPass")}, left={PlayerPrefs.GetInt("PhotoLeft")}, right={PlayerPrefs.GetInt("PhotoRight")}, creeking={GetBool("creekingComplete")}");
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        pause.SetActive(true);
        paused = true;
    }

    public void UnPause()
    {
        Time.timeScale = 1f;
        pause.SetActive(false);
        paused = false;
    }


}

//Stores the information needed to restart a time period
[System.Serializable]
public class PeriodCheckpoint
{
    public string startingScene;
    public TimePeriod period;
    public int actionsRemaining;

    public Dictionary<string, object> flags;
}
