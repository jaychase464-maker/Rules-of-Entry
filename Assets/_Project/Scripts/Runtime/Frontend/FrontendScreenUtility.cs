using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TrooperStudios.RulesOfEntry.Frontend
{
    internal static class FrontendScreenUtility
    {
        public static Font CreateMenuFont(int referenceSize)
        {
            Font font = null;

            try
            {
                font = Font.CreateDynamicFontFromOSFont(
                    "Bahnschrift Condensed",
                    referenceSize);
            }
            catch
            {
                // Fall through to Unity's built-in runtime font.
            }

            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>(
                    "LegacyRuntime.ttf");
            }

            return font;
        }

        public static Canvas CreateScreenCanvas(string name, int sortingOrder)
        {
            GameObject canvasObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode =
                CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule));
        }

        public static Image CreateFullScreenArtwork(
            Transform parent,
            Sprite sprite,
            Color color)
        {
            GameObject containerObject = new GameObject(
                "ArtworkContainer",
                typeof(RectTransform));

            containerObject.transform.SetParent(parent, false);

            RectTransform container =
                containerObject.GetComponent<RectTransform>();

            Stretch(container);

            GameObject artworkObject = new GameObject(
                "Artwork",
                typeof(RectTransform),
                typeof(Image),
                typeof(AspectRatioFitter));

            artworkObject.transform.SetParent(container, false);

            RectTransform artworkRect =
                artworkObject.GetComponent<RectTransform>();

            Stretch(artworkRect);

            Image image = artworkObject.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.preserveAspect = false;
            image.raycastTarget = false;

            AspectRatioFitter fitter =
                artworkObject.GetComponent<AspectRatioFitter>();

            fitter.aspectMode =
                AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = 16f / 9f;

            return image;
        }

        public static Image CreateSolid(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax,
            Color color,
            bool raycastTarget = false)
        {
            GameObject gameObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Image));

            gameObject.transform.SetParent(parent, false);

            RectTransform rect =
                gameObject.GetComponent<RectTransform>();

            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            Image image = gameObject.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = raycastTarget;

            return image;
        }

        public static Text CreateText(
            string name,
            Transform parent,
            Font font,
            string value,
            int fontSize,
            FontStyle fontStyle,
            TextAnchor alignment,
            Color color,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            GameObject gameObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Text));

            gameObject.transform.SetParent(parent, false);

            RectTransform rect =
                gameObject.GetComponent<RectTransform>();

            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            Text text = gameObject.GetComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow =
                HorizontalWrapMode.Overflow;
            text.verticalOverflow =
                VerticalWrapMode.Overflow;
            text.raycastTarget = false;

            return text;
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
