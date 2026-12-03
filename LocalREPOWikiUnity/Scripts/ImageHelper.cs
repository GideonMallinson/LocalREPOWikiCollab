using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class ImageManager
{
    private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
     public static Sprite GetSprite(string filename)
    {
        Debug.Log($"GetSprite called with filename: {filename}");
        if (string.IsNullOrEmpty(filename))
            return null;
        string key = Path.GetFileNameWithoutExtension(filename);
        if (cache.TryGetValue(key, out Sprite cached))
            return cached;
        Sprite sprite = Resources.Load<Sprite>("Images/" + key);

        if (sprite == null)
            Debug.Log("NULL");

        cache[key] = sprite;
        return sprite;
    }
}
