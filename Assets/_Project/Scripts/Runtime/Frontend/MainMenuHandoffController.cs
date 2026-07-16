using UnityEngine;
using UnityEngine.UI;

namespace TrooperStudios.RulesOfEntry.Frontend
{
    /// <summary>
    /// Deliberate endpoint for Visual Milestone 1A.
    /// This is not the final main menu; it confirms that the boot flow
    /// completed and handed control to the next frontend scene.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuHandoffController : MonoBehaviour
    {
        private readonly Color background = new Color(0.004f, 0.008f, 0.012f, 1f);
        private readonly Color panel = new Color(0.012f, 0.021f, 0.029f, 0.96f);
        private readonly Color blue = new Color(0.03f, 0.38f, 0.88f, 1f);
        private readonly Color text = new Color(0.86f, 0.89f, 0.92f, 1f);
        private readonly Color muted = new Color(0.48f, 0.56f, 0.64f, 1f);

        private Font font;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildScreen();
        }

        private void BuildScreen()
        {
            GameObject canvasObject = new GameObject(
                "ROE_MainMenuHandoffCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();

            Image backgroundImage = CreateImage(
                "Background",
                canvasRect,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                background);

            backgroundImage.rectTransform.offsetMin = Vector2.zero;
            backgroundImage.rectTransform.offsetMax = Vector2.zero;

            Image leftPanel = CreateImage(
                "OperationsPanel",
                canvasRect,
                new Vector2(0f, 0f),
                new Vector2(0.42f, 1f),
                Vector2.zero,
                panel);

            leftPanel.rectTransform.offsetMin = Vector2.zero;
            leftPanel.rectTransform.offsetMax = Vector2.zero;

            CreateImage(
                "BlueEdge",
                canvasRect,
                new Vector2(0.42f, 0f),
                new Vector2(0.423f, 1f),
                Vector2.zero,
                blue);

            CreateText(
                canvasRect,
                "CALDER METROPOLITAN POLICE",
                24,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                muted,
                new Vector2(0.045f, 0.82f),
                new Vector2(0.38f, 0.91f));

            CreateText(
                canvasRect,
                "SPECIAL RESPONSE SECTION",
                46,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                text,
                new Vector2(0.045f, 0.66f),
                new Vector2(0.38f, 0.82f));

            CreateText(
                canvasRect,
                "FRONTEND HANDOFF\nCOMPLETE",
                70,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                text,
                new Vector2(0.49f, 0.48f),
                new Vector2(0.93f, 0.72f));

            CreateText(
                canvasRect,
                "VISUAL MILESTONE 1A",
                26,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                blue,
                new Vector2(0.49f, 0.40f),
                new Vector2(0.86f, 0.48f));

            CreateText(
                canvasRect,
                "Boot sequence successfully transferred control to the frontend.\n" +
                "The final main menu will be designed and approved separately.",
                24,
                FontStyle.Normal,
                TextAnchor.UpperLeft,
                muted,
                new Vector2(0.49f, 0.22f),
                new Vector2(0.9f, 0.4f));

            CreateText(
                canvasRect,
                "CONNECTED TO HQ  •  SYSTEM READY",
                17,
                FontStyle.Bold,
                TextAnchor.UpperRight,
                muted,
                new Vector2(0.64f, 0.92f),
                new Vector2(0.95f, 0.97f));

            CreateText(
                canvasRect,
                "TROOPER STUDIOS  /  RULES OF ENTRY",
                16,
                FontStyle.Normal,
                TextAnchor.LowerRight,
                muted,
                new Vector2(0.62f, 0.025f),
                new Vector2(0.95f, 0.08f));
        }

        private Image CreateImage(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 sizeDelta,
            Color color)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            gameObject.transform.SetParent(parent, false);

            RectTransform rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.sizeDelta = sizeDelta;

            Image image = gameObject.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private void CreateText(
            Transform parent,
            string value,
            int size,
            FontStyle style,
            TextAnchor alignment,
            Color color,
            Vector2 anchorMin,
            Vector2 anchorMax)
        {
            GameObject gameObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
            gameObject.transform.SetParent(parent, false);

            RectTransform rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Text uiText = gameObject.GetComponent<Text>();
            uiText.font = font;
            uiText.text = value;
            uiText.fontSize = size;
            uiText.fontStyle = style;
            uiText.alignment = alignment;
            uiText.color = color;
            uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
            uiText.verticalOverflow = VerticalWrapMode.Overflow;
            uiText.raycastTarget = false;

            Shadow shadow = gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
            shadow.effectDistance = new Vector2(2f, -2f);
        }
    }
}
