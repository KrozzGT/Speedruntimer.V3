using System.IO;
using UnityEngine;

namespace SpeedrunTimerPro
{
    public static class SaveSystem
    {
        private static string path = "UserData/SpeedrunTimerSplits.json";

        public static void Save()
        {
            File.WriteAllText(path, "saved");
        }

        public static void Load()
        {
            if (!File.Exists(path))
                File.WriteAllText(path, "saved");
        }
    }
}
