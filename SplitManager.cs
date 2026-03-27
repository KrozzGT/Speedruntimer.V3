using System.Collections.Generic;
using UnityEngine;

namespace SpeedrunTimerPro
{
    public static class SplitManager
    {
        public static List<string> splits = new List<string>();
        public static List<float> times = new List<float>();

        public static int currentSplit = -1;

        public static void NewSplit(string levelName)
        {
            if (splits.Contains(levelName)) return;

            splits.Add(levelName);
            times.Add((float)TimerMod.RunTimer.Elapsed.TotalSeconds);
            currentSplit++;
        }

        public static void ResetSplits()
        {
            splits.Clear();
            times.Clear();
            currentSplit = -1;
        }

        public static void DrawSplits()
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 20;

            for (int i = 0; i < splits.Count; i++)
            {
                style.normal.textColor = (i == currentSplit) ? Color.green : Color.white;

                GUI.Label(new Rect(20, 80 + i * 25, 500, 25),
                    splits[i] + " - " + times[i].ToString("F2"));
            }
        }
    }
}
