using UnityEngine;

namespace Orbyte
{
    public static class Progress
    {
        public const int LevelCount = 30;

        public static int Stars(int level) => PlayerPrefs.GetInt("stars" + level, 0);
        public static bool Unlocked(int level) => level == 1 || Stars(level - 1) > 0;

        public static void Save(int level, int stars)
        {
            if (stars <= Stars(level)) return;
            PlayerPrefs.SetInt("stars" + level, stars);
            PlayerPrefs.Save();
        }

        public static int Next()
        {
            for (int i = 1; i <= LevelCount; i++) if (Stars(i) == 0) return i;
            return LevelCount;
        }

        public static int Total()
        {
            int t = 0;
            for (int i = 1; i <= LevelCount; i++) t += Stars(i);
            return t;
        }

        public static bool Get(string key, bool fallback) => PlayerPrefs.GetInt(key, fallback ? 1 : 0) == 1;

        public static void Set(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            for (int i = 1; i <= LevelCount; i++) PlayerPrefs.DeleteKey("stars" + i);
            PlayerPrefs.DeleteKey("story");
            PlayerPrefs.Save();
        }
    }
}
