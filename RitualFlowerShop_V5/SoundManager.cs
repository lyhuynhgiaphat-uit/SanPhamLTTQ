using System;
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
        private static int soundCounter = 0;

        private static void PlayMp3(string fileName)
        {
            if (IsMuted) return;

            try
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", fileName);
                if (!File.Exists(fullPath)) return;

                soundCounter++;
                string alias = $"sfx_{soundCounter}";

                mciSendString($"open \"{fullPath}\" type mpegvideo alias {alias}", null, 0, IntPtr.Zero);
                mciSendString($"play {alias}", null, 0, IntPtr.Zero);
            }
            catch (Exception)
            {
                throw;
            }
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