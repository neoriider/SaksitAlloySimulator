using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Station1_PickSteel : MonoBehaviour
{
    [Header("System References")]
    public PageManager pageManager;

    [Header("UI Elements")]
    public TextMeshProUGUI orderDetailText;
    public TextMeshProUGUI feedbackText;

    [Header("Steel Buttons")]
    public Button boxSteelButton;
    public Button flatBarButton;
    public Button roundBarButton;
    public Button alloySheetButton;

    private int targetSteelIndex;
    private string[] steelNames = { "Box Steel", "Flat Bar", "Round Bar", "Alloy Sheet" };
    private string[] productNames = { "Alloy Gate Frame", "Curved Stair Railing", "Window Grille", "Thai Scroll Signboard" };

    private bool isTransitioning = false;

    void OnEnable()
    {
        GenerateNewOrder();
    }

    void Start()
    {
        if (boxSteelButton != null) boxSteelButton.onClick.AddListener(() => SelectSteel(0));
        if (flatBarButton != null) flatBarButton.onClick.AddListener(() => SelectSteel(1));
        if (roundBarButton != null) roundBarButton.onClick.AddListener(() => SelectSteel(2));
        if (alloySheetButton != null) alloySheetButton.onClick.AddListener(() => SelectSteel(3));
    }

    public void GenerateNewOrder()
    {
        isTransitioning = false;
        targetSteelIndex = Random.Range(0, steelNames.Length);

        PlayerPrefs.SetInt("CurrentSteelType", targetSteelIndex);
        PlayerPrefs.SetString("CurrentProductName", productNames[targetSteelIndex]);

        if (orderDetailText != null)
        {
            orderDetailText.text = $"<b>ORDER:</b> {productNames[targetSteelIndex]}\n<color=#FFD700>REQUIRED: {steelNames[targetSteelIndex]}</color>";
        }

        if (feedbackText != null)
        {
            feedbackText.text = "Select the required metal from the rack.";
            feedbackText.color = Color.white;
        }
    }

    private void SelectSteel(int selectedIndex)
    {
        if (isTransitioning) return;

        if (selectedIndex == targetSteelIndex)
        {
            isTransitioning = true;
            if (feedbackText != null)
            {
                feedbackText.text = $"CORRECT! {steelNames[selectedIndex]} picked. Moving to Cutting Station...";
                feedbackText.color = Color.green;
            }
            StartCoroutine(GoToNextStation());
        }
        else
        {
            if (feedbackText != null)
            {
                feedbackText.text = $"WRONG METAL! That is {steelNames[selectedIndex]}. Check the order!";
                feedbackText.color = new Color(1f, 0.35f, 0.35f);
            }
        }
    }

    private IEnumerator GoToNextStation()
    {
        yield return new WaitForSeconds(1.0f);
        if (pageManager != null)
        {
            pageManager.SendMessage("ShowPage", 2, SendMessageOptions.DontRequireReceiver);
        }
    }
}