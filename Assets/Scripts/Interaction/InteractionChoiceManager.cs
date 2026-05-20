using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class InteractionChoiceManager : MonoBehaviour
{
    public static InteractionChoiceManager Instance;

    [Header("UI Panel")]
    public GameObject choicePanel;
    public TextMeshProUGUI titleText;
    public Button optionOneButton;
    public Button optionTwoButton;
    public TextMeshProUGUI optionOneText;
    public TextMeshProUGUI optionTwoText;

    private bool isChoosing = false;
    private Action optionOneAction;
    private Action optionTwoAction;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("There is more than one InteractionChoiceManager in the scene.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (choicePanel != null)
        {
            choicePanel.SetActive(false);
        }

        if (optionOneButton != null)
        {
            optionOneButton.onClick.RemoveAllListeners();
            optionOneButton.onClick.AddListener(ChooseOptionOne);
        }

        if (optionTwoButton != null)
        {
            optionTwoButton.onClick.RemoveAllListeners();
            optionTwoButton.onClick.AddListener(ChooseOptionTwo);
        }
    }

    private void Update()
    {
        if (!isChoosing) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseChoice();
        }
    }

    public void ShowChoice(string title, string optionOne, string optionTwo, Action onOptionOne, Action onOptionTwo)
    {
        if (choicePanel == null)
        {
            Debug.LogWarning("ChoicePanel is missing.");
            return;
        }

        isChoosing = true;

        optionOneAction = onOptionOne;
        optionTwoAction = onOptionTwo;

        if (titleText != null)
        {
            titleText.text = title;
        }

        if (optionOneText != null)
        {
            optionOneText.text = optionOne;
        }

        if (optionTwoText != null)
        {
            optionTwoText.text = optionTwo;
        }

        choicePanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ChooseOptionOne()
    {
        optionOneAction?.Invoke();
        CloseChoice();
    }

    private void ChooseOptionTwo()
    {
        optionTwoAction?.Invoke();
        CloseChoice();
    }

    public void CloseChoice()
    {
        isChoosing = false;

        optionOneAction = null;
        optionTwoAction = null;

        if (choicePanel != null)
        {
            choicePanel.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public bool IsChoosing()
    {
        return isChoosing;
    }
}