using System;
using TMPro;
using UnityEngine;
using Yarn.Unity;

public class ActionUIScript : MonoBehaviour
{
    public GameObject[] actionIcons;
    public TMP_Text time;

    // Items
    public GameObject paper;
    public GameObject chapelPass;
    public GameObject chapelCredits;
    public TMP_Text chapelCreditCount;
    public GameObject speaker;
    public GameObject posters;
    public GameObject food;
    public TMP_Text foodText;
    public GameObject spikeball;
    public GameObject milk;
    public GameObject towel;
    public GameObject itemDrawer;

    public GameObject paperCrumbled;

    public GameObject photoLeft;
    public GameObject photoRight;

    private DialogueRunner _dialogue;
    private bool showingItems = false;

    void Start()
    {
        UpdateActions();
        _dialogue = FindAnyObjectByType<DialogueRunner>();
    }

    void Update()
    {
        UpdateActions();
        UpdateItems();
    }

    void UpdateActions()
    {
        // GameManager may briefly be null during restart
        if (GameManagerScript.instance == null)
            return;


        int remaining = GameManagerScript.instance.actionsRemaining;

        for (int i = 0; i < actionIcons.Length; i++)
        {
            if (actionIcons[i] != null)
            {
                actionIcons[i].SetActive(i < remaining);
            }
        }

        time.text = GameManagerScript.instance.currentPeriod.ToString();


    }

    // [TODO] sprites instead of generic squares?
    // [TODO] provide background for items to be more visible (see BTD6 for example)
    void UpdateItems()
    {
        // [TODO] indicate different types of paper
        itemDrawer.SetActive(showingItems);
        paper.SetActive(showingItems && (1 == (int)GameManagerScript.instance.flags["hasPaper"]));
        paperCrumbled.SetActive(showingItems && (2 == (int)GameManagerScript.instance.flags["hasPaper"]));
        chapelPass.SetActive(showingItems && (bool) GameManagerScript.instance.flags["hasChapelPass"]);
        chapelCredits.SetActive(showingItems && (0 != (int) GameManagerScript.instance.flags["currentCredits"]));
        chapelCreditCount.text = $"{(int) GameManagerScript.instance.flags["currentCredits"]} x";
        speaker.SetActive(showingItems && (bool) GameManagerScript.instance.flags["speakerStolen"]);
        posters.SetActive(showingItems && (bool) GameManagerScript.instance.flags["posters"]);
        _dialogue.VariableStorage.TryGetValue("$gotGregsFood", out bool gotGregsFood);
        _dialogue.VariableStorage.TryGetValue("$boughtMeal", out bool boughtMeal);
        _dialogue.VariableStorage.TryGetValue("$gavePeterFood", out bool gavePeterFood);
        bool starving = (bool) GameManagerScript.instance.flags["starving"];
        int foodCount = 0;
        if (gotGregsFood)
            foodCount++;
        if (boughtMeal)
            foodCount++;
        if (gavePeterFood)
            foodCount--;
        if (!starving)
            foodCount--;
        food.SetActive(showingItems && (foodCount > 0));
        foodText.text = $"{foodCount} x";
        spikeball.SetActive(showingItems && (bool) GameManagerScript.instance.flags["hasSpikeballNet"]);
        milk.SetActive(showingItems && (bool) GameManagerScript.instance.flags["hasMilk"]);
        towel.SetActive(showingItems && (bool) GameManagerScript.instance.flags["hasTowel"]);
        photoLeft.SetActive(showingItems && (bool)GameManagerScript.instance.flags["PhotoLeft"]);
        photoRight.SetActive(showingItems && (bool)GameManagerScript.instance.flags["PhotoRight"]);
    }

    public void ToggleItems()
    {
        showingItems = !showingItems;
    }
}