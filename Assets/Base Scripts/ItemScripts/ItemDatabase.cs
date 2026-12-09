using System.Collections.Generic;
using System.IO;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

public static class ItemDatabase
{
    private static Dictionary<string, Item> items = new Dictionary<string, Item>();

    public static void LoadItems(string folderName = "Items")
    {
        items.Clear();
        string folderPath = Path.Combine(Application.streamingAssetsPath, folderName);

        if (!Directory.Exists(folderPath))
        {
            Debug.LogError($"Папку з предметами не знайдено: {folderPath}");
            return;
        }

        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        string[] files = Directory.GetFiles(folderPath);

        foreach (string filePath in files)
        {
            string ext = Path.GetExtension(filePath).ToLower();
            if (ext != ".yaml" && ext != ".yml") continue;
            Debug.Log($"[ItemDatabase] Парсинг файлу: {Path.GetFileName(filePath)}");

            string yamlContent = File.ReadAllText(filePath);
            string fileName = Path.GetFileNameWithoutExtension(filePath).ToLower();

            if (fileName.Contains("weapon"))
            {
                List<weapon> loadedWeapons = deserializer.Deserialize<List<weapon>>(yamlContent);
                if (loadedWeapons == null) continue;

                foreach (weapon w in loadedWeapons)
                {
                    if (!items.ContainsKey(w.id))
                        items.Add(w.id, w);
                }
            }
            else
            {
                List<Item> loadedItems = deserializer.Deserialize<List<Item>>(yamlContent);
                if (loadedItems == null) continue;

                foreach (Item item in loadedItems)
                {
                    if (!items.ContainsKey(item.id))
                        items.Add(item.id, item);
                }
            }
        }

        Debug.Log($"[ItemDatabase] Завантажено предметів: {items.Count}");
    }
    //Get item by ID
    public static Item GetItem(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        if (items.TryGetValue(id, out Item item))
        {
            return item;
        }

        Debug.LogWarning($"Айтем з ід '{id}' не знайдео.");
        return null;
    }

    public static weapon GetWeapon(string id)
    {
        return GetItem(id) as weapon;
    }
};