
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject chapelPass;
    [SerializeField] private GameObject photoLeft;
    [SerializeField] private GameObject photoRight;

    private Toggle usingChapelPass;
    private Toggle usingPhotoLeft;
    private Toggle usingPhotoRight;

    public GameObject instructionScreen;
    public GameObject mainScreen;

    public GameObject completionStar;

    private void Start()
    {
        usingChapelPass = chapelPass.GetComponentInChildren<Toggle>();
        if (PlayerPrefs.GetInt("hasChapelPass") == 0)
        {
            chapelPass.SetActive(false);
        }

        usingPhotoLeft = photoLeft.GetComponentInChildren<Toggle>();
        if (PlayerPrefs.GetInt("PhotoLeft") == 0)
        {
            photoLeft.SetActive(false);
        }

        usingPhotoRight = photoRight.GetComponentInChildren<Toggle>();
        if (PlayerPrefs.GetInt("PhotoRight") == 0)
        {
            photoRight.SetActive(false);
        }

        completionStar.SetActive(PlayerPrefs.GetInt("FinalRouteCompleted", 0) == 1);
    }

    public void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }

    public void StartGame()
    {
        if (PlayerPrefs.GetInt("hasChapelPass") == 1 && usingChapelPass.isOn)
        {
            PlayerPrefs.SetInt("usingChapelPass", 1);
        }
        else
        {
            PlayerPrefs.SetInt("usingChapelPass", 0);
        }

        if (PlayerPrefs.GetInt("PhotoLeft") == 1 && usingPhotoLeft.isOn)
        {
            PlayerPrefs.SetInt("usingPhotoLeft", 1);
        }
        else
        {
            PlayerPrefs.SetInt("usingPhotoLeft", 0);
        }

        if (PlayerPrefs.GetInt("PhotoRight") == 1 && usingPhotoRight.isOn)
        {
            PlayerPrefs.SetInt("usingPhotoRight", 1);
        }
        else
        {
            PlayerPrefs.SetInt("usingPhotoRight", 0);
        }

        PlayerPrefs.Save();

        SceneManager.LoadScene("Hall");
    }

    public void Instructions()
    {
        mainScreen.SetActive(false);
        instructionScreen.SetActive(true);
    }

    public void Back()
    {
        instructionScreen.SetActive(false);
        mainScreen.SetActive(true);
    }
}
