
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;
using Sirenix.OdinInspector;

public class FeedbackUIController : MonoBehaviour
{
    [Title("Feedback Panels")]

    [SerializeField]
    private GameObject winPanel;

    [SerializeField]
    private GameObject losePanel;


    [Title("Win Panel Text")]

    [SerializeField]
    private TMP_Text winScoreText;

    [SerializeField]
    private TMP_Text objectivesText;

    [SerializeField]
    private TMP_Text completionText;


    [Title("Lose Panel Text")]

    [SerializeField]
    private TMP_Text loseScoreText;

    [SerializeField]
    private TMP_Text reasonText;


    [Title("Win Panel Buttons")]

    [SerializeField]
    private Button winRetryButton;

    [SerializeField]
    private Button winMainMenuButton;


    [Title("Lose Panel Buttons")]

    [SerializeField]
    private Button loseRetryButton;

    [SerializeField]
    private Button loseMainMenuButton;


    [Title("Scene Settings")]

    [SerializeField]
    private string gameplaySceneName = "GameScene";

    [SerializeField]
    private string mainMenuSceneName = "MainMenu";


    [Title("Animation Settings")]

    [SerializeField]
    private float animationDuration = 0.6f;

    [SerializeField]
    private Ease animationEase = Ease.OutBack;


    private RectTransform winRect;
    private RectTransform loseRect;


    private void Awake()
    {
        winRect = winPanel.GetComponent<RectTransform>();
        loseRect = losePanel.GetComponent<RectTransform>();

        winPanel.SetActive(false);
        losePanel.SetActive(false);

        winRetryButton.onClick.AddListener(RetryLevel);
        loseRetryButton.onClick.AddListener(RetryLevel);

        winMainMenuButton.onClick.AddListener(ReturnToMainMenu);
        loseMainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }


    private void Start()
    {
        if (GameSessionData.missionWon)
        {
            ShowWinPanel();
        }
        else if (GameSessionData.missionFailed)
        {
            ShowLosePanel();
        }
        else
        {
            Debug.LogWarning("No mission result was recorded!");
        }
    }


    private void ShowWinPanel()
    {
        winPanel.SetActive(true);

        winScoreText.text =
            "FINAL SCORE: " + GameSessionData.FinalScore;

        objectivesText.text =
            "OBJECTIVES COMPLETED: " +
            GameSessionData.keysCollected + " / 3";

        completionText.text =
            "COMPLETION TIME: " +
            FormatTime(GameSessionData.completionTime);

        winRect.localScale = Vector3.zero;

        winRect.DOScale(
            Vector3.one,
            animationDuration
        ).SetEase(animationEase);
    }


    private void ShowLosePanel()
    {
        losePanel.SetActive(true);

        loseScoreText.text =
            "FINAL SCORE: " + GameSessionData.FinalScore;

        reasonText.text = "Player lost all of their lives";

        loseRect.localScale = Vector3.zero;

        loseRect.DOScale(
            Vector3.one,
            animationDuration
        ).SetEase(animationEase);
    }


    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);

        int seconds = Mathf.FloorToInt(time % 60f);

        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }


    [Title("Button Functions")]

    public void RetryLevel()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }


    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }


    [Button("Preview Win Panel")]
    private void PreviewWinPanel()
    {
        ShowWinPanel();
    }


    [Button("Preview Lose Panel")]
    private void PreviewLosePanel()
    {
        ShowLosePanel();
    }
}
