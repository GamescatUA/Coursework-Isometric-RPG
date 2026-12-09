using System.IO;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

public class YamlCharacterLoader
{
    public static Character LoadCharacter(string fileName)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

        if (!File.Exists(filePath))
        {
            Debug.LogError($"YAML-файл не знайдено: {filePath}");
            return null;
        }

        string yamlContent = File.ReadAllText(filePath);

        var deserializer = new DeserializerBuilder()
    .WithNamingConvention(CamelCaseNamingConvention.Instance)
    .IgnoreUnmatchedProperties()
    .Build();

        CharacterTemplate template = deserializer.Deserialize<CharacterTemplate>(yamlContent);
        Character character = new Character(template);

        if (template.StartingItems != null)
        {
            foreach (string itemId in template.StartingItems)
            {
                character.Inventory.AddItem(itemId);
            }
        }

        return character;
    }
}