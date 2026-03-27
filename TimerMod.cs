using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;

[assembly: MelonInfo(typeof(SpeedrunTimerPro.TimerMod), "Speedrun Timer Pro", "2.0.0", "KrozzBL")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace SpeedrunTimerPro
{
    public class TimerMod : MelonMod
    {
        public static Stopwatch RunTimer = new Stopwatch();
        public static bool RunStarted = false;

        public override void OnInitializeMelon()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SaveSystem.Load();
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            string name = scene.name.ToLower();

            if (name.Contains("menu"))
            {
                RunTimer.Reset();
                RunStarted = false;
                SplitManager.ResetSplits();
                return;
            }

            if (!RunStarted)
            {
                RunTimer.Start();
                RunStarted = true;
            }

            SplitManager.NewSplit(scene.name);
        }

        public override void OnGUI()
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 30;
            style.normal.textColor = Color.white;

            GUI.Label(new Rect(20, 20, 300, 50),
                RunTimer.Elapsed.ToString(@"hh\:mm\:ss\.ff"), style);

            SplitManager.DrawSplits();
        }

        public override void OnApplicationQuit()
        {
            SaveSystem.Save();
        }
    }
}
