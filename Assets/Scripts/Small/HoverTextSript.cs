using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class HoverTextSript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private string message;
    [SerializeField] private string conditionFlag;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private RawImage textBackground;
    private RawImage _image;

    private bool visible = false;

    private void Start()
    {
        _image = GetComponent<RawImage>();
    }

    void Update()
    {
        if (PlayerPrefs.HasKey(conditionFlag) && PlayerPrefs.GetInt(conditionFlag) == 1)
        {
            messageText.SetText(message);
            _image.color = Color.white;
        }
        else
        {
            messageText.SetText(string.Concat(Enumerable.Repeat("?", 8)));
            _image.color = Color.gray4;
        }

        messageText.gameObject.SetActive(visible);
        textBackground.gameObject.SetActive(visible);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        visible = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        visible = false;
    }
}
