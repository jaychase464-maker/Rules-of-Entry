using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace TrooperStudios.RulesOfEntry.Frontend
{
    /// <summary>
    /// Minimal campaign-save discovery used by the main menu.
    /// Continue Campaign is shown only when at least one active, readable
    /// campaign save exists.
    /// </summary>
    public static class CampaignSaveService
    {
        [Serializable]
        private sealed class CampaignSaveHeader
        {
            public int schemaVersion = 1;
            public string campaignId;
            public string lastSavedUtc;
            public bool isActive = true;
        }

        public static string CampaignSaveDirectory =>
            Path.Combine(Application.persistentDataPath, "Saves", "Campaigns");

        public static bool TryGetMostRecentActiveSave(out string savePath)
        {
            savePath = string.Empty;

            if (!Directory.Exists(CampaignSaveDirectory))
            {
                return false;
            }

            string[] candidates;

            try
            {
                candidates = Directory.GetFiles(
                    CampaignSaveDirectory,
                    "*.json",
                    SearchOption.TopDirectoryOnly);
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    $"[Rules of Entry] Could not inspect campaign saves: {exception.Message}");

                return false;
            }

            DateTime newestTimestamp = DateTime.MinValue;
            string newestPath = string.Empty;

            foreach (string candidate in candidates)
            {
                if (!TryReadValidHeader(candidate, out DateTime timestamp))
                {
                    continue;
                }

                if (timestamp <= newestTimestamp)
                {
                    continue;
                }

                newestTimestamp = timestamp;
                newestPath = candidate;
            }

            if (string.IsNullOrWhiteSpace(newestPath))
            {
                return false;
            }

            savePath = newestPath;
            return true;
        }

        public static bool HasActiveCampaignSave()
        {
            return TryGetMostRecentActiveSave(out _);
        }

        private static bool TryReadValidHeader(
            string path,
            out DateTime timestamp)
        {
            timestamp = DateTime.MinValue;

            try
            {
                FileInfo file = new FileInfo(path);

                if (!file.Exists || file.Length < 8)
                {
                    return false;
                }

                string json = File.ReadAllText(path);
                CampaignSaveHeader header =
                    JsonUtility.FromJson<CampaignSaveHeader>(json);

                if (header == null ||
                    header.schemaVersion <= 0 ||
                    !header.isActive ||
                    string.IsNullOrWhiteSpace(header.campaignId))
                {
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(header.lastSavedUtc) &&
                    DateTime.TryParse(
                        header.lastSavedUtc,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal |
                        DateTimeStyles.AdjustToUniversal,
                        out DateTime parsedTimestamp))
                {
                    timestamp = parsedTimestamp;
                }
                else
                {
                    timestamp = file.LastWriteTimeUtc;
                }

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    $"[Rules of Entry] Ignoring unreadable campaign save " +
                    $"'{path}': {exception.Message}");

                return false;
            }
        }

#if UNITY_EDITOR
        public static string CreateDevelopmentCampaignSave()
        {
            Directory.CreateDirectory(CampaignSaveDirectory);

            CampaignSaveHeader header = new CampaignSaveHeader
            {
                schemaVersion = 1,
                campaignId = "development-test-campaign",
                lastSavedUtc = DateTime.UtcNow.ToString("O"),
                isActive = true
            };

            string path = Path.Combine(
                CampaignSaveDirectory,
                "development-test-campaign.json");

            File.WriteAllText(
                path,
                JsonUtility.ToJson(header, true));

            return path;
        }

        public static void DeleteDevelopmentCampaignSave()
        {
            string path = Path.Combine(
                CampaignSaveDirectory,
                "development-test-campaign.json");

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
#endif
    }
}
