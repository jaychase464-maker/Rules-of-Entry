using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrooperStudios.RulesOfEntry.Frontend
{
    [DisallowMultipleComponent]
    public sealed class BootSequenceController : MonoBehaviour
    {
        [Header("Approved Screens")]
        [SerializeField] private Sprite studioSplash;
        [SerializeField] private Sprite legalScreen;
        [SerializeField] private Sprite titleReveal;
        [SerializeField] private Sprite loadingScreenBase;

        [Header("Scene Handoff")]
        [SerializeField] private string mainMenuSceneName =
            "ROE_MainMenu";

        [Header("Pacing")]
        [SerializeField, Min(0.05f)] private float fadeDuration =
            0.65f;
        [SerializeField, Min(0.25f)] private float studioHoldDuration =
            2.4f;
        [SerializeField, Min(0.25f)] private float titleHoldDuration =
            2.8f;
        [SerializeField, Min(1f)] private float minimumLoadingDuration =
            4.2f;

        private Canvas canvas;
        private GameObject activeScreen;
        private CanvasGroup activeGroup;
        private bool legalAcknowledged;

        private readonly Color black =
            new Color(0f, 0f, 0f, 1f);

        private readonly Color tacticalBlue =
            new Color(0.04f, 0.39f, 0.94f, 1f);

        private readonly Color mutedText =
            new Color(0.63f, 0.69f, 0.75f, 1f);

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            FrontendScreenUtility.EnsureEventSystem();
            canvas = FrontendScreenUtility.CreateScreenCanvas(
                "ROE_BootCanvas",
                5000);
        }

        private void Start()
        {
            StartCoroutine(RunSequence());
        }

        private void Update()
        {
            if (activeScreen == null ||
                activeScreen.name != "LegalScreen")
            {
                return;
            }

            bool keyboardPressed =
                Keyboard.current != null &&
                (Keyboard.current.enterKey.wasPressedThisFrame ||
                 Keyboard.current.numpadEnterKey.wasPressedThisFrame ||
                 Keyboard.current.spaceKey.wasPressedThisFrame);

            bool gamepadPressed =
                Gamepad.current != null &&
                Gamepad.current.buttonSouth.wasPressedThisFrame;

            if (keyboardPressed || gamepadPressed)
            {
                legalAcknowledged = true;
            }
        }

        private IEnumerator RunSequence()
        {
            yield return ShowTimedArtwork(
                "StudioSplash",
                studioSplash,
                studioHoldDuration,
                1.015f);

            yield return ShowLegalScreen();

            yield return ShowTimedArtwork(
                "TitleReveal",
                titleReveal,
                titleHoldDuration,
                1.01f);

            yield return ShowLoadingScreen();
        }

        private IEnumerator ShowTimedArtwork(
            string screenName,
            Sprite artwork,
            float holdDuration,
            float targetScale)
        {
            BuildArtworkScreen(screenName, artwork);

            RectTransform artworkRect =
                activeScreen.transform
                    .Find("ArtworkContainer/Artwork")
                    .GetComponent<RectTransform>();

            artworkRect.localScale = Vector3.one;

            yield return Fade(0f, 1f, fadeDuration);

            float elapsed = 0f;

            while (elapsed < holdDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / holdDuration);
                artworkRect.localScale =
                    Vector3.one * Mathf.Lerp(1f, targetScale, t);

                yield return null;
            }

            yield return Fade(1f, 0f, fadeDuration);
            Destroy(activeScreen);
            activeScreen = null;
        }

        private IEnumerator ShowLegalScreen()
        {
            legalAcknowledged = false;
            BuildArtworkScreen("LegalScreen", legalScreen);

            Button invisibleButton = CreateLegalButton();
            invisibleButton.onClick.AddListener(
                () => legalAcknowledged = true);

            yield return Fade(0f, 1f, fadeDuration);

            while (!legalAcknowledged)
            {
                yield return null;
            }

            yield return Fade(1f, 0f, fadeDuration);
            Destroy(activeScreen);
            activeScreen = null;
        }

        private IEnumerator ShowLoadingScreen()
        {
            BuildArtworkScreen(
                "LoadingScreen",
                loadingScreenBase);

            Image progressFill;
            Text progressPercent;
            CreateLoadingOverlay(
                out progressFill,
                out progressPercent);

            yield return Fade(0f, 1f, fadeDuration);

            if (!Application.CanStreamedLevelBeLoaded(
                    mainMenuSceneName))
            {
                progressPercent.text = "SCENE MISSING";

                Debug.LogError(
                    $"[Rules of Entry] Scene " +
                    $"'{mainMenuSceneName}' is not available. " +
                    "Run the Milestone 1A setup tool.");

                yield break;
            }

            AsyncOperation operation =
                SceneManager.LoadSceneAsync(mainMenuSceneName);

            operation.allowSceneActivation = false;

            float elapsed = 0f;
            float displayed = 0f;

            while (elapsed < minimumLoadingDuration ||
                   operation.progress < 0.9f)
            {
                elapsed += Time.unscaledDeltaTime;

                float sceneProgress =
                    Mathf.Clamp01(operation.progress / 0.9f);

                float timedProgress =
                    Mathf.Clamp01(
                        elapsed / minimumLoadingDuration);

                float target = Mathf.Min(
                    0.96f,
                    Mathf.Max(sceneProgress, timedProgress));

                displayed = Mathf.MoveTowards(
                    displayed,
                    target,
                    Time.unscaledDeltaTime * 0.38f);

                SetProgress(
                    progressFill,
                    progressPercent,
                    displayed);

                yield return null;
            }

            while (displayed < 1f)
            {
                displayed = Mathf.MoveTowards(
                    displayed,
                    1f,
                    Time.unscaledDeltaTime * 1.25f);

                SetProgress(
                    progressFill,
                    progressPercent,
                    displayed);

                yield return null;
            }

            yield return new WaitForSecondsRealtime(0.25f);
            yield return Fade(1f, 0f, fadeDuration);

            operation.allowSceneActivation = true;
        }

        private void BuildArtworkScreen(
            string screenName,
            Sprite artwork)
        {
            if (activeScreen != null)
            {
                Destroy(activeScreen);
            }

            activeScreen = new GameObject(
                screenName,
                typeof(RectTransform),
                typeof(CanvasGroup));

            activeScreen.transform.SetParent(
                canvas.transform,
                false);

            FrontendScreenUtility.Stretch(
                activeScreen.GetComponent<RectTransform>());

            activeGroup =
                activeScreen.GetComponent<CanvasGroup>();

            activeGroup.alpha = 0f;

            FrontendScreenUtility.CreateSolid(
                "BlackBackground",
                activeScreen.transform,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                black);

            FrontendScreenUtility.CreateFullScreenArtwork(
                activeScreen.transform,
                artwork,
                Color.white);
        }

        private Button CreateLegalButton()
        {
            Image image = FrontendScreenUtility.CreateSolid(
                "LegalContinueButton",
                activeScreen.transform,
                new Vector2(0.27f, 0.12f),
                new Vector2(0.73f, 0.24f),
                Vector2.zero,
                Vector2.zero,
                new Color(1f, 1f, 1f, 0.002f),
                true);

            Button button = image.gameObject.AddComponent<Button>();

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.pressedColor = Color.white;
            colors.selectedColor = Color.white;
            button.colors = colors;

            return button;
        }

        private void CreateLoadingOverlay(
            out Image progressFill,
            out Text progressPercent)
        {
            Font font =
                FrontendScreenUtility.CreateMenuFont(28);

            FrontendScreenUtility.CreateText(
                "LoadingLabel",
                activeScreen.transform,
                font,
                "LOADING MISSION DATA",
                24,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                tacticalBlue,
                new Vector2(0.11f, 0.075f),
                new Vector2(0.6f, 0.125f),
                Vector2.zero,
                Vector2.zero);

            Image track =
                FrontendScreenUtility.CreateSolid(
                    "ProgressTrack",
                    activeScreen.transform,
                    new Vector2(0.11f, 0.052f),
                    new Vector2(0.73f, 0.07f),
                    Vector2.zero,
                    Vector2.zero,
                    new Color(0.11f, 0.15f, 0.19f, 1f));

            progressFill =
                FrontendScreenUtility.CreateSolid(
                    "ProgressFill",
                    track.transform,
                    Vector2.zero,
                    new Vector2(0f, 1f),
                    Vector2.zero,
                    Vector2.zero,
                    tacticalBlue);

            progressFill.rectTransform.pivot =
                new Vector2(0f, 0.5f);

            progressPercent =
                FrontendScreenUtility.CreateText(
                    "ProgressPercent",
                    activeScreen.transform,
                    font,
                    "0%",
                    34,
                    FontStyle.Bold,
                    TextAnchor.MiddleRight,
                    tacticalBlue,
                    new Vector2(0.745f, 0.045f),
                    new Vector2(0.81f, 0.09f),
                    Vector2.zero,
                    Vector2.zero);
        }

        private static void SetProgress(
            Image progressFill,
            Text progressPercent,
            float value)
        {
            value = Mathf.Clamp01(value);

            RectTransform rect =
                progressFill.rectTransform;

            rect.anchorMax =
                new Vector2(value, 1f);

            progressPercent.text =
                $"{Mathf.RoundToInt(value * 100f)}%";
        }

        private IEnumerator Fade(
            float from,
            float to,
            float duration)
        {
            activeGroup.alpha = from;

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;

                float t =
                    Mathf.Clamp01(elapsed / duration);

                t = t * t * (3f - 2f * t);

                activeGroup.alpha =
                    Mathf.LerpUnclamped(from, to, t);

                yield return null;
            }

            activeGroup.alpha = to;
        }
    }
}
