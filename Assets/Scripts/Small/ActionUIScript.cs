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

    private DialogueRunner _dialogue;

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
    // [TODO] implement hide / stow of items drawer
    // [TODO] provide background for items to be more visible (see BTD6 for example)
    void UpdateItems()
    {
        // [TODO] indicate different types of paper
        paper.SetActive(0 != (int)GameManagerScript.instance.flags["hasPaper"]);
        chapelPass.SetActive((bool) GameManagerScript.instance.flags["hasChapelPass"]);
        chapelCredits.SetActive(0 != (int) GameManagerScript.instance.flags["currentCredits"]);
        chapelCreditCount.text = $"{(int) GameManagerScript.instance.flags["currentCredits"]} x";
        speaker.SetActive((bool) GameManagerScript.instance.flags["speakerStolen"]);
        posters.SetActive((bool) GameManagerScript.instance.flags["posters"]);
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
        food.SetActive(foodCount > 0);
        foodText.text = $"{foodCount} x";
        spikeball.SetActive((bool) GameManagerScript.instance.flags["hasSpikeballNet"]);
        milk.SetActive((bool) GameManagerScript.instance.flags["hasMilk"]);
        towel.SetActive((bool) GameManagerScript.instance.flags["hasTowel"]);
    }
}