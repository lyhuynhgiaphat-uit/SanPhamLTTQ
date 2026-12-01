using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;

namespace SpaceshipWar
{
    static public class TextureManager
    {
        static private Dictionary<string, Image> textureCache = new Dictionary<string, Image>();

        static public void LoadImagesFromFolder(string folderName)
        {
            string folderPath = Path.Combine(AppContext.BaseDirectory, folderName);

            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Folder not found: {folderPath}");
            }

            string[] imageFiles = Directory.GetFiles(folderPath, "*.png");

            foreach (string file in imageFiles)
            {
                string key = Path.GetFileNameWithoutExtension(file);

                if (!textureCache.ContainsKey(key))
                {
                    textureCache[key] = Image.FromFile(file);
                }
            }
        }

        public static void Info()
        {
            foreach(KeyValuePair<string,Image> k in textureCache)
            {
                var tex = TextureManager.GetTexture(k.Key);
                try
                {
                   _=tex.Width;   // throws ArgumentException if disposed
                }
                catch (ArgumentException)
                {
                    MessageBox.Show(k.Key+"Texture was disposed!");
                }
            }
        }
        static public Image GetTexture(string name)
        {
            if (textureCache.ContainsKey(name))
            {
                return textureCache[name];
            }

            throw new KeyNotFoundException($"Texture '{name}' was not found in the cache.");
        }

        static public void UnloadAll()
        {
            foreach (var img in textureCache.Values) img.Dispose();
            textureCache.Clear();
        }
    }
}