
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Sirenix.OdinInspector;

public class GameUIController : MonoBehaviour
{
    // ==================================
    // PLAYER REFERENCES
    // ==================================

    [Title("Player Reference")]
    [SerializeField, Required]
    private PlayerHealth playerHealth;


    // ==================================
    // HEART UI
    // ==================================

    [Title("Heart UI")]
    [SerializeField, Required]
    private Image[] heartImages;

    [SerializeField, Required]
    private Sprite fullHeart;

    [SerializeField, Required]
    private Sprite emptyHeart;


    // ==================================
    // TIMER UI
    // ==================================

    [Title("Timer UI")]
    [SerializeField, Required]
    private TMP_Text timerText;

    [SerializeField]
    private bool startTimerOnAwake = true;

    [SerializeField, ReadOnly]
    private float elapsedTime;

    [SerializeField, ReadOnly]
    private bool isTimerRunning;


    // ==================================
    // PAUSE MENU
    // ==================================

    [Title("Pause Menu")]

    [SerializeField, Required]
    private Image pauseBG;

    [SerializeField, Required]
    private RectTransform pauseMenu;

    [SerializeField, Required]
    private RectTransform openTarget;

    [SerializeField, Required]
    private RectTransform closeTarget;

    [SerializeField, Range(0f, 1f)]
    private float overlayAlpha = 0.65f;

    [SerializeField, MinValue(0.01f)]
    private float pauseAnimationDuration = 0.5f;

    [SerializeField]
    private Ease pauseEase = Ease.OutBack;

    [SerializeField]
    private Ease resumeEase = Ease.InBack;

    [SerializeField, ReadOnly]
    private bool isPaused;

    private bool isTransitioning;


    // ==================================
    // DOTWEEN HEALTH SETTINGS
    // ==================================

    [Title("Heart Animation Settings")]

    [SerializeField, MinValue(0.01f)]
    private float animationDuration = 0.3f;

    [SerializeField, MinValue(0f)]
    private float punchStrength = 0.3f;

    [SerializeField, MinValue(1)]
    private int vibrato = 5;

    private int lastHealth = -1;


    // ==================================
    // INITIALIZATION
    // ==================================

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged += UpdateHealthUI;

        PlayerHealth.OnPlayerDeath += HandlePlayerDeath;
    }

    private void Start()
    {
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth is not assigned!");
            return;
        }

        RefreshHearts(false);

        pauseBG.color = new Color(
            pauseBG.color.r,
            pauseBG.color.g,
            pauseBG.color.b,
            0f
        );

        pauseBG.raycastTarget = false;

        pauseMenu.position = closeTarget.position;

        if (startTimerOnAwake)
            StartTimer();
        else
            UpdateTimerDisplay();
    }


    // ==================================
    // UPDATE
    // ==================================

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }

        if (isTimerRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }


    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHealthUI;

        PlayerHealth.OnPlayerDeath -= HandlePlayerDeath;

        pauseMenu?.DOKill();
        pauseBG?.DOKill();

        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;
        }
    }


    // ==================================
    // HEALTH SYSTEM
    // ==================================

    private void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        RefreshHearts(true);
    }

    private void RefreshHearts(bool animate)
    {
        int currentHealth = Mathf.Clamp(
            playerHealth.health,
            0,
            playerHealth.maxHealth
        );

        int maxHealth = playerHealth.maxHealth;

        for (int i = 0; i < heartImages.Length; i++)
        {
            Image heart = heartImages[i];

            if (heart == null)
                continue;

            heart.enabled = i < maxHealth;

            if (i >= maxHealth)
                continue;

            heart.sprite = i < currentHealth
                ? fullHeart
                : emptyHeart;
        }

        if (animate && currentHealth < lastHealth)
        {
            int lostHeartIndex = currentHealth;

            if (lostHeartIndex >= 0 &&
                lostHeartIndex < heartImages.Length &&
                heartImages[lostHeartIndex] != null)
            {
                Transform heartTransform =
                    heartImages[lostHeartIndex].transform;

                heartTransform.DOKill();

                heartTransform.localScale = Vector3.one;

                heartTransform.DOPunchScale(
                    Vector3.one * punchStrength,
                    animationDuration,
                    vibrato
                );
            }
        }

        lastHealth = currentHealth;
    }


    // ==================================
    // TIMER SYSTEM
    // ==================================

    [Button("Start Timer")]
    public void StartTimer()
    {
        if (playerHealth != null && playerHealth.health <= 0)
            return;

        isTimerRunning = true;
    }

    [Button("Stop Timer")]
    public void StopTimer()
    {
        isTimerRunning = false;
    }

    public void CompleteLevel()
    {
        StopTimer();

        GameSessionData.CompleteLevel(elapsedTime);
    }

    [Button("Reset Timer")]
    public void ResetTimer()
    {
        elapsedTime = 0f;
        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);

        timerText.text =
            "TIME\n" +
            minutes.ToString("00") + ":" +
            seconds.ToString("00");
    }


    // ==================================
    // PAUSE MENU SYSTEM
    // ==================================

    private void TogglePause()
    {
        if (isTransitioning)
            return;

        if (playerHealth != null && playerHealth.health <= 0)
            return;

        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    [Button("Pause Game")]
    public void PauseGame()
    {
        if (isPaused || isTransitioning)
            return;

        if (playerHealth != null && playerHealth.health <= 0)
            return;

        isPaused = true;
        isTransitioning = true;

        Time.timeScale = 0f;

        pauseBG.raycastTarget = true;

        pauseMenu.DOKill();
        pauseBG.DOKill();

        Sequence pauseSequence = DOTween.Sequence();

        pauseSequence.SetUpdate(true);

        pauseSequence.Join(
            pauseMenu.DOMove(
                openTarget.position,
                pauseAnimationDuration
            ).SetEase(pauseEase)
        );

        pauseSequence.Join(
            pauseBG.DOFade(
                overlayAlpha,
                pauseAnimationDuration
            )
        );

        pauseSequence.OnComplete(() =>
        {
            isTransitioning = false;
        });
    }

    [Button("Resume Game")]
    public void ResumeGame()
    {
        if (!isPaused || isTransitioning)
            return;

        isTransitioning = true;

        pauseMenu.DOKill();
        pauseBG.DOKill();

        Sequence resumeSequence = DOTween.Sequence();

        resumeSequence.SetUpdate(true);

        resumeSequence.Join(
            pauseMenu.DOMove(
                closeTarget.position,
                pauseAnimationDuration
            ).SetEase(resumeEase)
        );

        resumeSequence.Join(
            pauseBG.DOFade(
                0f,
                pauseAnimationDuration
            )
        );

        resumeSequence.OnComplete(() =>
        {
            pauseBG.raycastTarget = false;

            Time.timeScale = 1f;

            isPaused = false;
            isTransitioning = false;
        });
    }


    // ==================================
    // PLAYER DEATH
    // ==================================

    private void HandlePlayerDeath()
    {
        StopTimer();

        GameSessionData.FailLevel(elapsedTime);

        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;
        }
    }


    // ==================================
    // TESTING
    // ==================================

    [Button("Test Damage")]
    private void TestDamage()
    {
        if (playerHealth != null)
            playerHealth.TakeDamage(1);
    }
}
