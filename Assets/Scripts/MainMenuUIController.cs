using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Sirenix.OdinInspector;

public class MainMenuUIController : MonoBehaviour
{
    [Title("Menu Panels")]

    [SerializeField]
    private RectTransform optionsMenuPanel;

    [SerializeField]
    private RectTransform controlsMenuPanel;

    [SerializeField]
    private RectTransform creditsMenuPanel;


    [Title("Menu Targets")]

    [SerializeField]
    private Transform openTarget;

    [SerializeField]
    private Transform closedTarget;


    [Title("Menu Buttons")]

    [SerializeField]
    private Button optionsButton;

    [SerializeField]
    private Button controlsButton;

    [SerializeField]
    private Button creditsButton;


    [Title("Animation Settings")]

    [SerializeField]
    private float slideDuration = 0.6f;

    [SerializeField]
    private Ease slideEase = Ease.OutCubic;


    private RectTransform currentOpenPanel;

    private Sequence menuSequence;


    private void Awake()
    {
        optionsButton.onClick.AddListener(OpenOptions);
        controlsButton.onClick.AddListener(OpenControls);
        creditsButton.onClick.AddListener(OpenCredits);

        optionsMenuPanel.position = closedTarget.position;
        controlsMenuPanel.position = closedTarget.position;
        creditsMenuPanel.position = closedTarget.position;
    }


    private void OpenOptions()
    {
        ToggleMenu(optionsMenuPanel);
    }


    private void OpenControls()
    {
        ToggleMenu(controlsMenuPanel);
    }


    private void OpenCredits()
    {
        ToggleMenu(creditsMenuPanel);
    }


    private void ToggleMenu(RectTransform selectedPanel)
    {
        menuSequence?.Kill();

        if (currentOpenPanel == selectedPanel)
        {
            menuSequence = DOTween.Sequence();

            menuSequence.Append(
                currentOpenPanel.DOMove(
                    closedTarget.position,
                    slideDuration
                ).SetEase(slideEase)
            );

            currentOpenPanel = null;

            return;
        }

        menuSequence = DOTween.Sequence();

        if (currentOpenPanel != null)
        {
            RectTransform previousPanel = currentOpenPanel;

            menuSequence.Append(
                previousPanel.DOMove(
                    closedTarget.position,
                    slideDuration
                ).SetEase(slideEase)
            );
        }

        menuSequence.Append(
            selectedPanel.DOMove(
                openTarget.position,
                slideDuration
            ).SetEase(slideEase)
        );

        currentOpenPanel = selectedPanel;
    }


    [Title("Odin Inspector Controls")]

    [Button("Close All Menus")]
    public void CloseAllMenus()
    {
        menuSequence?.Kill();

        menuSequence = DOTween.Sequence();

        menuSequence.Append(
            optionsMenuPanel.DOMove(
                closedTarget.position,
                slideDuration
            ).SetEase(slideEase)
        );

        menuSequence.Join(
            controlsMenuPanel.DOMove(
                closedTarget.position,
                slideDuration
            ).SetEase(slideEase)
        );

        menuSequence.Join(
            creditsMenuPanel.DOMove(
                closedTarget.position,
                slideDuration
            ).SetEase(slideEase)
        );

        currentOpenPanel = null;
    }
}
