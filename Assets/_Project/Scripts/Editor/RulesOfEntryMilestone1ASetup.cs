#if UNITY_EDITOR
using System.IO;
using System.Linq;
using TrooperStudios.RulesOfEntry.Frontend;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrooperStudios.RulesOfEntry.EditorTools
{
    public static class RulesOfEntryMilestone1ASetup
    {
        private const string Root = "Assets/_Project";
        private const string ArtFolder =
            Root + "/Art/Frontend/Milestone1A";
        private const string SceneFolder =
            Root + "/Scenes/Frontend";

        private const string SplashPath =
            ArtFolder + "/ROE_StudioSplash_Approved.png";
        private const string LegalPath =
            ArtFolder + "/ROE_Legal_Approved.png";
        private const string TitlePath =
            ArtFolder + "/ROE_TitleReveal_Approved.png";
        private const string LoadingPath =
            ArtFolder + "/ROE_Loading_ApprovedBase.png";
        private const string MainMenuBackgroundPath =
            ArtFolder + "/ROE_MainMenu_Background.png";
        private const string MainMenuTitlePath =
            ArtFolder + "/ROE_MainMenu_Title.png";

        private const string BootScenePath =
            SceneFolder + "/ROE_Boot.unity";
        private const string MainMenuScenePath =
            SceneFolder + "/ROE_MainMenu.unity";

        [MenuItem(
            "Tools/Trooper Studios/Rules of Entry/" +
            "Build Approved Visual Milestone 1A",
            priority = 100)]
        public static void BuildMilestone()
        {
            EnsureFolders();

            ConfigureSprite(SplashPath, false);
            ConfigureSprite(LegalPath, false);
            ConfigureSprite(TitlePath, false);
            ConfigureSprite(LoadingPath, false);
            ConfigureSprite(MainMenuBackgroundPath, false);
            ConfigureSprite(MainMenuTitlePath, true);

            Sprite splash =
                LoadRequiredSprite(SplashPath);
            Sprite legal =
                LoadRequiredSprite(LegalPath);
            Sprite title =
                LoadRequiredSprite(TitlePath);
            Sprite loading =
                LoadRequiredSprite(LoadingPath);
            Sprite mainMenuBackground =
                LoadRequiredSprite(MainMenuBackgroundPath);
            Sprite mainMenuTitle =
                LoadRequiredSprite(MainMenuTitlePath);

            if (splash == null ||
                legal == null ||
                title == null ||
                loading == null ||
                mainMenuBackground == null ||
                mainMenuTitle == null)
            {
                return;
            }

            CreateBootScene(
                splash,
                legal,
                title,
                loading);

            CreateMainMenuScene(
                mainMenuBackground,
                mainMenuTitle);

            ConfigureBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorSceneManager.OpenScene(
                BootScenePath,
                OpenSceneMode.Single);

            SceneAsset bootScene =
                AssetDatabase.LoadAssetAtPath<SceneAsset>(
                    BootScenePath);

            EditorSceneManager.playModeStartScene =
                bootScene;

            EditorUtility.DisplayDialog(
                "Rules of Entry — Milestone 1A",
                "The approved Milestone 1A implementation " +
                "was generated successfully.\n\n" +
                "Press Play to review the complete flow.\n\n" +
                "Continue Campaign is hidden unless a valid " +
                "active campaign save exists.",
                "Open ROE_Boot");
        }

        [MenuItem(
            "Tools/Trooper Studios/Rules of Entry/" +
            "Create Development Campaign Save",
            priority = 110)]
        public static void CreateDevelopmentSave()
        {
            string path =
                CampaignSaveService
                    .CreateDevelopmentCampaignSave();

            EditorUtility.DisplayDialog(
                "Rules of Entry",
                "Development campaign save created:\n\n" +
                path +
                "\n\nReload ROE_MainMenu to verify that " +
                "Continue Campaign appears.",
                "Close");
        }

        [MenuItem(
            "Tools/Trooper Studios/Rules of Entry/" +
            "Delete Development Campaign Save",
            priority = 111)]
        public static void DeleteDevelopmentSave()
        {
            CampaignSaveService
                .DeleteDevelopmentCampaignSave();

            EditorUtility.DisplayDialog(
                "Rules of Entry",
                "Development campaign save deleted.\n\n" +
                "Reload ROE_MainMenu to verify that " +
                "Continue Campaign disappears.",
                "Close");
        }

        private static void CreateBootScene(
            Sprite splash,
            Sprite legal,
            Sprite title,
            Sprite loading)
        {
            Scene scene =
                EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);

            scene.name = "ROE_Boot";

            CreateCamera();

            GameObject controllerObject =
                new GameObject(
                    "ROE_BootSequence",
                    typeof(BootSequenceController));

            BootSequenceController controller =
                controllerObject
                    .GetComponent<BootSequenceController>();

            SerializedObject serialized =
                new SerializedObject(controller);

            serialized.FindProperty("studioSplash")
                .objectReferenceValue = splash;

            serialized.FindProperty("legalScreen")
                .objectReferenceValue = legal;

            serialized.FindProperty("titleReveal")
                .objectReferenceValue = title;

            serialized.FindProperty("loadingScreenBase")
                .objectReferenceValue = loading;

            serialized.FindProperty("mainMenuSceneName")
                .stringValue = "ROE_MainMenu";

            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(
                scene,
                BootScenePath);
        }

        private static void CreateMainMenuScene(
            Sprite background,
            Sprite title)
        {
            Scene scene =
                EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);

            scene.name = "ROE_MainMenu";

            CreateCamera();

            GameObject controllerObject =
                new GameObject(
                    "ROE_MainMenu",
                    typeof(MainMenuController));

            MainMenuController controller =
                controllerObject
                    .GetComponent<MainMenuController>();

            SerializedObject serialized =
                new SerializedObject(controller);

            serialized.FindProperty("backgroundArtwork")
                .objectReferenceValue = background;

            serialized.FindProperty("titleArtwork")
                .objectReferenceValue = title;

            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(
                scene,
                MainMenuScenePath);
        }

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettingsScene[] otherScenes =
                EditorBuildSettings.scenes
                    .Where(scene =>
                        scene.path != BootScenePath &&
                        scene.path != MainMenuScenePath)
                    .ToArray();

            EditorBuildSettings.scenes =
                new[]
                {
                    new EditorBuildSettingsScene(
                        BootScenePath,
                        true),

                    new EditorBuildSettingsScene(
                        MainMenuScenePath,
                        true)
                }
                .Concat(otherScenes)
                .ToArray();
        }

        private static void CreateCamera()
        {
            GameObject cameraObject =
                new GameObject(
                    "Main Camera",
                    typeof(Camera),
                    typeof(AudioListener));

            cameraObject.tag = "MainCamera";

            Camera camera =
                cameraObject.GetComponent<Camera>();

            camera.clearFlags =
                CameraClearFlags.SolidColor;

            camera.backgroundColor =
                Color.black;
        }

        private static Sprite LoadRequiredSprite(
            string path)
        {
            Sprite sprite =
                AssetDatabase.LoadAssetAtPath<Sprite>(path);

            if (sprite != null)
            {
                return sprite;
            }

            EditorUtility.DisplayDialog(
                "Rules of Entry — Missing Asset",
                "Required Milestone 1A artwork is missing:\n\n" +
                path +
                "\n\nRe-extract the package into the Unity " +
                "project root.",
                "Close");

            return null;
        }

        private static void ConfigureSprite(
            string path,
            bool alphaIsTransparency)
        {
            AssetDatabase.ImportAsset(
                path,
                ImportAssetOptions.ForceUpdate);

            TextureImporter importer =
                AssetImporter.GetAtPath(path)
                    as TextureImporter;

            if (importer == null)
            {
                return;
            }

            importer.textureType =
                TextureImporterType.Sprite;

            importer.spriteImportMode =
                SpriteImportMode.Single;

            importer.alphaIsTransparency =
                alphaIsTransparency;

            importer.mipmapEnabled = false;
            importer.sRGBTexture = true;
            importer.maxTextureSize = 2048;
            importer.textureCompression =
                TextureImporterCompression.CompressedHQ;

            importer.SaveAndReimport();
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets", "_Project");
            EnsureFolder(Root, "Scenes");
            EnsureFolder(
                Root + "/Scenes",
                "Frontend");
            EnsureFolder(Root, "Art");
            EnsureFolder(
                Root + "/Art",
                "Frontend");
            EnsureFolder(
                Root + "/Art/Frontend",
                "Milestone1A");
        }

        private static void EnsureFolder(
            string parent,
            string child)
        {
            string fullPath =
                parent + "/" + child;

            if (!AssetDatabase.IsValidFolder(fullPath))
            {
                AssetDatabase.CreateFolder(
                    parent,
                    child);
            }
        }
    }
}
#endif
