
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

    void Start()
    {
        dialogueRunner.AddCommandHandler("NextCaveRoom", NextRoom);

        fadeOverlay.alpha = 0;

        for (int i = 0; i < rooms.Length; i++)
        {
            rooms[i].SetActive(i == currentRoom);
        }

        UpdateCameraBounds();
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

        player.GetComponent<Animator>().SetBool("isMoving", false);

        WilliePatrolScript willie = rooms[currentRoom].GetComponentInChildren<WilliePatrolScript>();

        if (willie != null)
            willie.enabled = false;

        yield return Fade(1);

        rooms[currentRoom].SetActive(false);

        currentRoom++;

        player.transform.position = spawnPoints[currentRoom].position;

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

        cameraScript.SetBounds(bounds.minX, bounds.maxX,bounds.minY, bounds.maxY);
    }

    IEnumerator Fade(float target)
    {
        float start = fadeOverlay.alpha;
        float elapsed = 0;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            fadeOverlay.alpha = Mathf.Lerp(
                start, target, elapsed / fadeDuration);

            yield return null;
        }

        fadeOverlay.alpha = target;
    }
}
