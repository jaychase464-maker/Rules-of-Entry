using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TrooperStudios.RulesOfEntry.Frontend
{
    [DisallowMultipleComponent]
    public sealed class MainMenuController :
        MonoBehaviour
    {
        private enum MainMenuAction
        {
            ContinueCampaign,
            NewCampaign,
            Operations,
            Training,
            Multiplayer,
            Settings,
            Credits,
            QuitGame
        }

        private sealed class MenuEntry
        {
            public MainMenuAction action;
            public Button button;
            public Text label;
            public Image selectedLine;
        }

        [Header("Approved Artwork")]
        [SerializeField] private Sprite backgroundArtwork;
        [SerializeField] private Sprite titleArtwork;

        private readonly List<MenuEntry> entries =
            new List<MenuEntry>();

        private Canvas canvas;
        private Font menuFont;
        private int selectedIndex;

        private readonly Color white =
            new Color(0.88f, 0.9f, 0.92f, 1f);

        private readonly Color muted =
            new Color(0.62f, 0.66f, 0.71f, 1f);

        private readonly Color blue =
            new Color(0.04f, 0.39f, 0.94f, 1f);

        private float nextNavigationTime;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            FrontendScreenUtility.EnsureEventSystem();

            menuFont =
                FrontendScreenUtility.CreateMenuFont(32);

            canvas =
                FrontendScreenUtility.CreateScreenCanvas(
                    "ROE_MainMenuCanvas",
                    1000);

            BuildMenu();
        }

        private void Start()
        {
            SelectEntry(0);
        }

        private void Update()
        {
            if (entries.Count == 0)
            {
                return;
            }

            bool moveUp = false;
            bool moveDown = false;
            bool submit = false;

            if (Keyboard.current != null)
            {
                moveUp =
                    Keyboard.current.upArrowKey.wasPressedThisFrame ||
                    Keyboard.current.wKey.wasPressedThisFrame;

                moveDown =
                    Keyboard.current.downArrowKey.wasPressedThisFrame ||
                    Keyboard.current.sKey.wasPressedThisFrame;

                submit =
                    Keyboard.current.enterKey.wasPressedThisFrame ||
                    Keyboard.current.numpadEnterKey.wasPressedThisFrame ||
                    Keyboard.current.spaceKey.wasPressedThisFrame;
            }

            if (Gamepad.current != null)
            {
                moveUp |=
                    Gamepad.current.dpad.up.wasPressedThisFrame;

                moveDown |=
                    Gamepad.current.dpad.down.wasPressedThisFrame;

                float vertical =
                    Gamepad.current.leftStick.ReadValue().y;

                if (Time.unscaledTime >= nextNavigationTime)
                {
                    if (vertical > 0.65f)
                    {
                        moveUp = true;
                        nextNavigationTime =
                            Time.unscaledTime + 0.22f;
                    }
                    else if (vertical < -0.65f)
                    {
                        moveDown = true;
                        nextNavigationTime =
                            Time.unscaledTime + 0.22f;
                    }
                }

                submit |=
                    Gamepad.current.buttonSouth.wasPressedThisFrame;
            }

            if (moveUp)
            {
                SelectEntry(
                    (selectedIndex - 1 + entries.Count) %
                    entries.Count);
            }
            else if (moveDown)
            {
                SelectEntry(
                    (selectedIndex + 1) %
                    entries.Count);
            }

            if (submit)
            {
                entries[selectedIndex].button.onClick.Invoke();
            }
        }

        private void BuildMenu()
        {
            FrontendScreenUtility.CreateSolid(
                "BlackBackground",
                canvas.transform,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                Color.black);

            FrontendScreenUtility.CreateFullScreenArtwork(
                canvas.transform,
                backgroundArtwork,
                Color.white);

            CreateTitle();
            CreateMenuEntries();
            CreateFooter();
        }

        private void CreateTitle()
        {
            GameObject titleObject = new GameObject(
                "RulesOfEntryTitle",
                typeof(RectTransform),
                typeof(Image));

            titleObject.transform.SetParent(
                canvas.transform,
                false);

            RectTransform rect =
                titleObject.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0.04f, 0.64f);
            rect.anchorMax = new Vector2(0.31f, 0.95f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image =
                titleObject.GetComponent<Image>();

            image.sprite = titleArtwork;
            image.preserveAspect = true;
            image.color = Color.white;
            image.raycastTarget = false;
        }

        private void CreateMenuEntries()
        {
            bool hasSave =
                CampaignSaveService.TryGetMostRecentActiveSave(
                    out _);

            List<(MainMenuAction action, string label)> definitions =
                new List<(MainMenuAction, string)>();

            if (hasSave)
            {
                definitions.Add(
                    (MainMenuAction.ContinueCampaign,
                     "CONTINUE CAMPAIGN"));
            }

            definitions.Add(
                (MainMenuAction.NewCampaign,
                 "NEW CAMPAIGN"));

            definitions.Add(
                (MainMenuAction.Operations,
                 "OPERATIONS"));

            definitions.Add(
                (MainMenuAction.Training,
                 "TRAINING"));

            definitions.Add(
                (MainMenuAction.Multiplayer,
                 "MULTIPLAYER"));

            definitions.Add(
                (MainMenuAction.Settings,
                 "SETTINGS"));

            definitions.Add(
                (MainMenuAction.Credits,
                 "CREDITS"));

            definitions.Add(
                (MainMenuAction.QuitGame,
                 "QUIT GAME"));

            float startY = 0.55f;
            float rowHeight = 0.052f;
            float gap = 0.012f;

            for (int index = 0;
                 index < definitions.Count;
                 index++)
            {
                float top =
                    startY - index * (rowHeight + gap);

                float bottom = top - rowHeight;

                CreateMenuEntry(
                    definitions[index].action,
                    definitions[index].label,
                    bottom,
                    top);
            }
        }

        private void CreateMenuEntry(
            MainMenuAction action,
            string label,
            float bottom,
            float top)
        {
            Image hitArea =
                FrontendScreenUtility.CreateSolid(
                    $"Menu_{action}",
                    canvas.transform,
                    new Vector2(0.042f, bottom),
                    new Vector2(0.32f, top),
                    Vector2.zero,
                    Vector2.zero,
                    new Color(0f, 0f, 0f, 0.001f),
                    true);

            Button button =
                hitArea.gameObject.AddComponent<Button>();

            button.transition =
                Selectable.Transition.None;

            Image selectedLine =
                FrontendScreenUtility.CreateSolid(
                    "SelectedLine",
                    hitArea.transform,
                    new Vector2(0f, 0.14f),
                    new Vector2(0.012f, 0.86f),
                    Vector2.zero,
                    Vector2.zero,
                    blue);

            Text text =
                FrontendScreenUtility.CreateText(
                    "Label",
                    hitArea.transform,
                    menuFont,
                    label,
                    32,
                    FontStyle.Normal,
                    TextAnchor.MiddleLeft,
                    muted,
                    new Vector2(0.04f, 0f),
                    new Vector2(1f, 1f),
                    Vector2.zero,
                    Vector2.zero);

            MenuEntry entry = new MenuEntry
            {
                action = action,
                button = button,
                label = text,
                selectedLine = selectedLine
            };

            int entryIndex = entries.Count;

            button.onClick.AddListener(
                () => Activate(entry));

            EventTrigger trigger =
                hitArea.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry enter =
                new EventTrigger.Entry
                {
                    eventID =
                        EventTriggerType.PointerEnter
                };

            enter.callback.AddListener(
                _ => SelectEntry(entryIndex));

            trigger.triggers.Add(enter);

            entries.Add(entry);
        }

        private void CreateFooter()
        {
            FrontendScreenUtility.CreateText(
                "Location",
                canvas.transform,
                menuFont,
                "CALDER CITY, USA",
                18,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                blue,
                new Vector2(0.04f, 0.035f),
                new Vector2(0.18f, 0.08f),
                Vector2.zero,
                Vector2.zero);

            FrontendScreenUtility.CreateText(
                "BuildLabel",
                canvas.transform,
                menuFont,
                "PRE-ALPHA BUILD",
                16,
                FontStyle.Normal,
                TextAnchor.MiddleLeft,
                muted,
                new Vector2(0.18f, 0.035f),
                new Vector2(0.31f, 0.08f),
                Vector2.zero,
                Vector2.zero);

            FrontendScreenUtility.CreateText(
                "Studio",
                canvas.transform,
                menuFont,
                "TROOPER STUDIOS",
                16,
                FontStyle.Normal,
                TextAnchor.MiddleRight,
                muted,
                new Vector2(0.78f, 0.035f),
                new Vector2(0.95f, 0.08f),
                Vector2.zero,
                Vector2.zero);
        }

        private void SelectEntry(int index)
        {
            if (entries.Count == 0)
            {
                return;
            }

            selectedIndex =
                Mathf.Clamp(index, 0, entries.Count - 1);

            for (int current = 0;
                 current < entries.Count;
                 current++)
            {
                bool selected =
                    current == selectedIndex;

                entries[current].selectedLine.enabled =
                    selected;

                entries[current].label.color =
                    selected ? white : muted;

                entries[current].label.fontStyle =
                    selected
                        ? FontStyle.Bold
                        : FontStyle.Normal;
            }

            entries[selectedIndex].button.Select();
        }

        private void Activate(MenuEntry entry)
        {
            switch (entry.action)
            {
                case MainMenuAction.ContinueCampaign:
                    if (CampaignSaveService
                        .TryGetMostRecentActiveSave(
                            out string savePath))
                    {
                        Debug.Log(
                            "[Rules of Entry] Continue Campaign " +
                            $"requested for '{savePath}'. " +
                            "Campaign loading will be connected " +
                            "during the campaign/save milestone.");
                    }
                    break;

                case MainMenuAction.NewCampaign:
                    Debug.Log(
                        "[Rules of Entry] New Campaign requested. " +
                        "The campaign creation flow will be " +
                        "implemented after its visual mockup " +
                        "is approved.");
                    break;

                case MainMenuAction.Operations:
                    Debug.Log(
                        "[Rules of Entry] Operations requested.");
                    break;

                case MainMenuAction.Training:
                    Debug.Log(
                        "[Rules of Entry] Training requested.");
                    break;

                case MainMenuAction.Multiplayer:
                    Debug.Log(
                        "[Rules of Entry] Multiplayer requested.");
                    break;

                case MainMenuAction.Settings:
                    Debug.Log(
                        "[Rules of Entry] Settings requested.");
                    break;

                case MainMenuAction.Credits:
                    Debug.Log(
                        "[Rules of Entry] Credits requested.");
                    break;

                case MainMenuAction.QuitGame:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying =
                        false;
#else
                    Application.Quit();
#endif
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
