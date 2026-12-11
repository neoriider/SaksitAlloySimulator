using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("System References")]
    public PageManager pageManager;

    [Header("UI Elements")]
    public RectTransform logoTransform;

    [Header("Main Buttons")]
    public Button playButton;
    public Button howToPlayButton;
    public Button settingsButton;
    public Button quitButton;

    [Header("Popups")]
    public GameObject howToPlayPopup;
    public GameObject settingsPopup;

    private Vector3 logoStartPos;

    private void Start()
    {
        if (logoTransform != null)
            logoStartPos = logoTransform.anchoredPosition;

        playButton.onClick.AddListener(OnPlayClicked);
        howToPlayButton.onClick.AddListener(() => TogglePopup(howToPlayPopup, true));
        settingsButton.onClick.AddListener(() => TogglePopup(settingsPopup, true));
        quitButton.onClick.AddListener(OnQuitClicked);
    }

    private void Update()
    {
        if (logoTransform != null)
        {
            float newY = logoStartPos.y + Mathf.Sin(Time.time * 2f) * 6f;
            logoTransform.anchoredPosition = new Vector2(logoStartPos.x, newY);
        }
    }

    private void OnPlayClicked()
    {
        if (pageManager != null)
        {
            pageManager.ShowPage(1);
        }
    }

    public void TogglePopup(GameObject popup, bool isOpen)
    {
        if (popup != null)
            popup.SetActive(isOpen);
    }

    private void OnQuitClicked()
    {
        Application.Quit();
    }
}