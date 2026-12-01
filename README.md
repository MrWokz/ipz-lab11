# Лабораторна робота №11. Патерн Factory Method

**Мета:** створювати об'єкти без прив'язки до конкретних класів.

Сцена: `Assets/Lab11_FactoryMethod/Scenes/Lab11_Factory.unity`.

## Що реалізовано
- `EnemyFactory.cs` — `IEnemy`, `Goblin`, `Troll` і статична фабрика `EnemyFactory.CreateEnemy(string)`.
- `EnemySpawner` — фабричний метод `CreateEnemy(string type)` на префабах (`Prefabs/Goblin`, `Troll`, `Orc`); кнопки `Spawn Goblin` / `Spawn Troll`.
- **Новий ворог без змін коду:** `EnemyData` (ScriptableObject) — `Data/OrcData.asset` додає кнопку `Spawn Orc`.
- **Самостійна робота:** `WeaponFactory` (меч, лук, магічна куля) з різною шкодою, дальністю й ефектом; вибір кнопками або клавішами `1/2/3`, атака — `Space`.

## Що спостерігати
Різні об'єкти створюються через єдиний метод; для нового типу (Orc) достатньо нового асета.

## Як відкрити
Відкрити теку проєкту в Unity Hub (**Unity 6.3 LTS, 6000.3.29f1**), відкрити сцену з теки `Assets/Lab11_FactoryMethod/Scenes` і натиснути **Play**.
