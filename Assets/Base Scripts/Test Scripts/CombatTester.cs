using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CombatLoggerTester : MonoBehaviour
{
    [Header("Посилання")]
    [SerializeField] private CombatManager combatManager;

    [Header("YAML-конфіги (у папці StreamingAssets)")]
    [SerializeField] private string playerYamlFile = "warrior.yaml";
    [SerializeField] private string enemyYamlFile = "goblin.yaml";

    private void OnEnable()
    {
        CombatEvents.OnLogMessage += HandleLogMessage;
        CombatEvents.OnTurnChanged += HandleTurnChanged;
        CombatEvents.OnCombatEnded += HandleCombatEnded;
        CombatEvents.OnInventoryChanged += HandleInventoryChanged;
    }

    private void OnDisable()
    {
        CombatEvents.OnLogMessage -= HandleLogMessage;
        CombatEvents.OnTurnChanged -= HandleTurnChanged;
        CombatEvents.OnCombatEnded -= HandleCombatEnded;
        CombatEvents.OnInventoryChanged -= HandleInventoryChanged;
    }

    private void Start()
    {
        if (combatManager == null)
        {
            combatManager = FindFirstObjectByType<CombatManager>();
        }

        // 1. Завантажуємо базу предметів
        ItemDatabase.LoadItems();

        // 2. Завантажуємо гравця та ворога з YAML
        Character player = YamlCharacterLoader.LoadCharacter(playerYamlFile);
        Character enemy = YamlCharacterLoader.LoadCharacter(enemyYamlFile);

        // Запасний варіант, якщо файл ворога ще не створений — клонуємо воїна для тесту
        if (enemy == null && player != null)
        {
            Debug.LogWarning($"[Tester] Файл {enemyYamlFile} не знайдено, для тесту створено копію {playerYamlFile}.");
            enemy = YamlCharacterLoader.LoadCharacter(playerYamlFile);
        }

        if (player == null || enemy == null)
        {
            Debug.LogError("[Tester] Не вдалося завантажити персонажів. Перевір наявність YAML-файлів у StreamingAssets.");
            return;
        }

        // Розділяємо сторони конфлікту
        player.IsPlayerControlled = true;
        enemy.IsPlayerControlled = false;

        Debug.Log("<color=cyan>[Tester] Керування: [1] Атака | [2] Захист | [3] Зілля | [4] Втеча | [Space] Завершити хід</color>");

        // 3. Запускаємо бій
        combatManager.StartCombat(new List<Character> { player, enemy });
    }

    private void Update()
    {
        if (combatManager == null || !combatManager.IsPlayerTurn) return;

        // [1] Атака по першому живому ворогу
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Character target = combatManager.TurnOrder
                .FirstOrDefault(c => !c.IsPlayerControlled && c.CurrentHealth > 0);

            if (target != null)
            {
                combatManager.PlayerAttack(target);
            }
        }
        // [2] Захисна стійка
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            combatManager.PlayerDefend();
        }
        // [3] Використання першого зілля з інвентарю активного персонажа
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            // Примітка: якщо список предметів у твоєму Inventory називається інакше (напр. itemsList), заміни .Items
            Item potion = combatManager.ActiveCharacter.Inventory.Items
                .FirstOrDefault(i => i.Type == ItemType.Consumable || i.Type == ItemType.Consumable);

            if (potion != null)
            {
                combatManager.PlayerUsePotion(potion);
            }
            else
            {
                Debug.LogWarning("[Tester] В інвентарі немає зілля!");
            }
        }
        // [4] Спроба втечі
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            combatManager.PlayerFlee();
        }
        // [Space] Примусове завершення ходу (якщо залишились очки руху чи бонусна дія)
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            combatManager.EndPlayerTurn();
        }
    }

    // --- Обробники подій шини ---

    private void HandleLogMessage(string message)
    {
        Debug.Log($"[Combat] {message}");
    }

    private void HandleTurnChanged(Character activeCharacter)
    {
        string side = activeCharacter.IsPlayerControlled ? "<color=green>ГРАВЕЦЬ</color>" : "<color=red>ВОРОГ</color>";
        Debug.Log($"[Turn] Активний боєць: <b>{activeCharacter.Name}</b> ({side}) | Ініціатива: {activeCharacter.Initiative}");
    }

    private void HandleInventoryChanged(Character character)
    {
        Debug.Log($"[Inventory] Оновився інвентар персонажа: {character.Name}");
    }

    private void HandleCombatEnded(bool playerWon)
    {
        string resultText = playerWon ? "<color=yellow>ПЕРЕМОГА!</color>" : "<color=orange>БІЙ ЗАВЕРШЕНО (Поразка або втеча)</color>";
        Debug.Log($"[Result] {resultText}");
    }
}