using System;
using System.Collections.Generic;
using System.IO;

namespace RitualFlowerShop_V5
{
    public static class SaveManager
    {
        public static string GetSaveFilePath(int slot)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"ritual_shop_v5_slot{slot}.sav");
        }

        public static int FindLatestSaveSlot()
        {
            int bestSlot = 0;
            DateTime latestTime = DateTime.MinValue;
            for (int i = 1; i <= 3; i++)
            {
                string path = GetSaveFilePath(i);
                if (File.Exists(path))
                {
                    DateTime wt = File.GetLastWriteTime(path);
                    if (wt > latestTime)
                    {
                        latestTime = wt;
                        bestSlot = i;
                    }
                }
            }
            return bestSlot;
        }

        public static string ReadSaveSummary(string path, int maxDemoDays)
        {
            try
            {
                var dict = ParseSaveDictionary(path);
                int d = dict.ContainsKey("Day") ? int.Parse(dict["Day"]) : 1;
                int c = dict.ContainsKey("Coins") ? int.Parse(dict["Coins"]) : 15;
                int served = dict.ContainsKey("TotalServed") ? int.Parse(dict["TotalServed"]) : 0;
                string phaseStr = dict.ContainsKey("Phase") ? dict["Phase"] : "PrepTime";
                string phaseVi = phaseStr == "MerchantEvening" ? "Đêm Thương Nhân"
                    : (phaseStr == "PrepTime" ? "Chuẩn bị" : "Đang đón khách");
                string t = File.GetLastWriteTime(path).ToString("HH:mm dd/MM");
                return $"Ngày {d}/{maxDemoDays} ({phaseVi}) | Xu: {c} | Đã phục vụ: {served} | {t}";
            }
            catch
            {
                return "Dữ liệu lưu V5 sẵn sàng";
            }
        }

        public static Dictionary<string, string> ParseSaveDictionary(string path)
        {
            var dict = new Dictionary<string, string>();
            foreach (var rawLine in File.ReadAllLines(path))
            {
                int eq = rawLine.IndexOf('=');
                if (eq > 0)
                {
                    string key = rawLine.Substring(0, eq).Trim();
                    string val = rawLine.Substring(eq + 1);
                    dict[key] = val;
                }
            }
            return dict;
        }
    }
}