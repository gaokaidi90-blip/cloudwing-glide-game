using System.Collections.Generic;
using UnityEngine;

namespace CloudWing.Data
{
    /// <summary>本地存档：关卡进度（星级/最佳分/最佳时间）、库存、设置。
    /// 联网竞速时以服务端为准；单人模式离线可玩。</summary>
    public class SaveRepository
    {
        private const string KeyProgress = "cw_progress";
        private const string KeyInventory = "cw_inventory";
        private const string KeySettings = "cw_settings";

        [System.Serializable]
        public class LevelProgress
        {
            public int levelId;
            public int stars;
            public float bestScore;
            public float bestDurationMs;
        }

        [System.Serializable]
        public class SaveData
        {
            public List<LevelProgress> progress = new();
            public Dictionary<string, int> inventory = new(); // itemId → quantity
            public float comfortSensitivity = 1f;
            public bool firstPersonView = false;
        }

        private static SaveData _data;

        public static SaveData Load()
        {
            if (_data != null) return _data;
            var json = PlayerPrefs.GetString(KeyProgress, "{}");
            _data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
            if (_data.progress == null) _data.progress = new();
            if (_data.inventory == null) _data.inventory = new();
            return _data;
        }

        public static void Save()
        {
            PlayerPrefs.SetString(KeyProgress, JsonUtility.ToJson(_data));
            PlayerPrefs.Save();
        }

        public static void UpdateLevelProgress(int levelId, int stars, float bestScore, float bestDurationMs)
        {
            var data = Load();
            var existing = data.progress.Find(p => p.levelId == levelId);
            if (existing == null)
            {
                existing = new LevelProgress { levelId = levelId };
                data.progress.Add(existing);
            }
            if (stars > existing.stars) existing.stars = stars;
            if (bestScore > existing.bestScore) existing.bestScore = bestScore;
            if (bestDurationMs > 0 && (existing.bestDurationMs <= 0 || bestDurationMs < existing.bestDurationMs))
                existing.bestDurationMs = bestDurationMs;
            Save();
        }

        public static int GetStars(int levelId)
        {
            var p = Load().progress.Find(x => x.levelId == levelId);
            return p?.stars ?? 0;
        }
    }
}
