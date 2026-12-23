using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace RitualFlowerShop_V5
{
    partial class Form1
    {
        private static readonly Dictionary<string, string> ErosionTextCache =
            new Dictionary<string, string>(StringComparer.Ordinal);

        private static readonly char[] ErosionGlyphs = { '▒', '§', '¤', '÷', '≈', '◊' };

        private bool IsLanguageErosionActive()
        {
            return currentDay >= MAX_DEMO_DAYS && (debuffLangVisual || eyeDebuffLevel >= 2);
        }

        private int GetLanguageErosionLevel()
        {
            if (currentDay < MAX_DEMO_DAYS)
                return 0;

            int level = debuffLangVisual ? 2 : 0;
            if (eyeDebuffLevel >= 2) level++;
            if (debuffLangVisual && eyeDebuffLevel >= 1) level++;
            return Math.Min(3, Math.Max(debuffLangVisual ? 1 : 0, level));
        }

        private static string GetRawCustomerDialogue(CustomerDef customer, bool useCorrupted, bool useRestored)
        {
            if (customer == null) return string.Empty;

            Type t = customer.GetType();
            string propName = useRestored
                ? "RestoredChimeDialogue"
                : (useCorrupted ? "CorruptedDialogue" : "FullDialogue");

            PropertyInfo prop = t.GetProperty(propName)
                ?? t.GetProperty("Dialogue")
                ?? t.GetProperty("Speech");

            return prop?.GetValue(customer)?.ToString() ?? string.Empty;
        }

        private string GetCustomerDialogueText(CustomerDef customer)
        {
            if (customer == null) return string.Empty;

            string raw = GetRawCustomerDialogue(
                customer,
                customer.IsDialogueCorrupted,
                customer.IsDialogueRestored);

            if (customer.IsDialogueRestored)
                return raw;

            if (currentDay < MAX_DEMO_DAYS)
                return customer.IsDialogueCorrupted ? (customer.CorruptedDialogue ?? raw) : raw;

            int level = GetLanguageErosionLevel();
            if (customer.IsDialogueCorrupted && level == 0)
                level = 1;

            if (level == 0)
                return raw;

            string key = $"{currentDay}|{customerIndex}|{customer.Name}|{level}|{raw.GetHashCode()}";
            if (ErosionTextCache.TryGetValue(key, out string cached))
                return cached;

            string eroded = ErodeVietnameseText(raw, level, key.GetHashCode());
            if (ErosionTextCache.Count > 256)
                ErosionTextCache.Clear();

            ErosionTextCache[key] = eroded;
            return eroded;
        }

        private string FormatGameTextWithErosion(string text, string contextKey = "ui", bool allowHeavyErosion = true)
        {
            if (string.IsNullOrEmpty(text) || currentDay < MAX_DEMO_DAYS)
                return text;

            int level = GetLanguageErosionLevel();
            if (level == 0) return text;
            if (!allowHeavyErosion) level = 1;

            string key = $"{contextKey}|{currentDay}|{level}|{text.GetHashCode()}";
            if (ErosionTextCache.TryGetValue(key, out string cached))
                return cached;

            string eroded = ErodeVietnameseText(text, level, key.GetHashCode());
            if (ErosionTextCache.Count > 256)
                ErosionTextCache.Clear();

            ErosionTextCache[key] = eroded;
            return eroded;
        }

        private static string ErodeVietnameseText(string input, int level, int seed)
        {
            Random localRng = new Random(seed);
            string[] tokens = input.Split(' ');
            var sb = new StringBuilder(input.Length + 16);

            double corruptChance = level == 1 ? 0.22 : (level == 2 ? 0.45 : 0.68);

            for (int i = 0; i < tokens.Length; i++)
            {
                if (i > 0) sb.Append(' ');
                string word = tokens[i];

                if (word.Length <= 2 || localRng.NextDouble() > corruptChance)
                {
                    sb.Append(word);
                    continue;
                }

                if (level == 1)
                {
                    sb.Append(word[0]);
                    for (int c = 1; c < word.Length; c++)
                        sb.Append(c == word.Length - 1 ? word[c] : ErosionGlyphs[localRng.Next(ErosionGlyphs.Length)]);
                }
                else if (level == 2)
                {
                    char[] chars = word.ToCharArray();
                    if (chars.Length >= 4)
                    {
                        int a = localRng.Next(1, chars.Length - 1);
                        int b = localRng.Next(1, chars.Length - 1);
                        char tmp = chars[a];
                        chars[a] = chars[b];
                        chars[b] = tmp;
                    }
                    for (int c = 1; c < chars.Length; c++)
                    {
                        if (localRng.Next(100) < 45)
                            chars[c] = ErosionGlyphs[localRng.Next(ErosionGlyphs.Length)];
                    }
                    sb.Append(chars);
                }
                else
                {
                    if (localRng.Next(100) < 55)
                    {
                        sb.Append(word[0]);
                        sb.Append(ErosionGlyphs[localRng.Next(ErosionGlyphs.Length)]);
                        sb.Append(ErosionGlyphs[localRng.Next(ErosionGlyphs.Length)]);
                    }
                    else
                    {
                        sb.Append("???");
                    }
                }
            }

            return sb.ToString();
        }

        private void ClearLanguageErosionCache()
        {
            ErosionTextCache.Clear();
        }
    }
}