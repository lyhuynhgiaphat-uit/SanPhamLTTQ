using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace RitualFlowerShop_V5
{
    public static class SoundManager
    {
        [DllImport("winmm.dll")]
        private static extern long mciSendString(string strCommand, StringBuilder strReturn, int iReturnLength, IntPtr hwndCallback);

        public static bool IsMuted { get; set; } = false;
        private static bool initialized = false;
        private static readonly HashSet<string> LoadedAliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static readonly string[] AllSoundFiles =
        {
            "sfx_shelf.mp3",
            "sfx_chooseflower.mp3",
            "sfx_pageflip.mp3",
            "sfx_customer.mp3",
            "sfx_success.mp3",
            "sfx_fail.mp3",
            "sfx_debuff.mp3"
        };

        public static void PreloadAll()
        {
            if (initialized) return;
            initialized = true;

            foreach (string file in AllSoundFiles)
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", file);
                if (!File.Exists(fullPath)) continue;

                string alias = Path.GetFileNameWithoutExtension(file);
                mciSendString($"open \"{fullPath}\" type mpegvideo alias {alias}", null, 0, IntPtr.Zero);
                LoadedAliases.Add(alias);
            }
        }

        private static void PlayMp3(string fileName)
        {
            if (IsMuted) return;
            if (!initialized) PreloadAll();

            string alias = Path.GetFileNameWithoutExtension(fileName);
            if (!LoadedAliases.Contains(alias)) return;

            mciSendString($"seek {alias} to start", null, 0, IntPtr.Zero);
            mciSendString($"play {alias}", null, 0, IntPtr.Zero);
        }

        public static void DisposeAll()
        {
            foreach (string alias in LoadedAliases)
                mciSendString($"close {alias}", null, 0, IntPtr.Zero);
            LoadedAliases.Clear();
            initialized = false;
        }

        public static void PlayShelf() => PlayMp3("sfx_shelf.mp3");
        public static void PlayChooseFlower() => PlayMp3("sfx_chooseflower.mp3");
        public static void PlayPageFlip() => PlayMp3("sfx_pageflip.mp3");
        public static void PlayCustomer() => PlayMp3("sfx_customer.mp3");
        public static void PlaySuccess() => PlayMp3("sfx_success.mp3");
        public static void PlayFail() => PlayMp3("sfx_fail.mp3");
        public static void PlayDebuff() => PlayMp3("sfx_debuff.mp3");
    }
}