using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class BalancingRunPickups : MonoBehaviour
{
    private enum Kind { Key, Star, Heart, Coin }

    private const int KeyCap = 3;
    internal const int KeyEliteWindow = 5;
    private const int HeartCap = 4;
    private const int CoinCap = 10;
    private const float HeartChance = .08f;
    private const float CoinChance = HeartChance * 3f;
    private const float HealFraction = .10f;
    private const float PickupRange = .7f;

    private sealed class Drop
    {
        public Kind Kind;
        public SpriteRenderer View;
        public Vector2 Origin;
        public float SpawnedAt;
    }

    private readonly List<Drop> drops = new List<Drop>();
    private readonly Sprite[][] frames = new Sprite[4][];
    private EnemySpawner spawner;
    private MapManager map;
    private WaveManager waves;
    private GameManager game;
    private int keysDropped, keysCollected, goldCollected, defeatedKeyElites;
    internal int Gold => goldCollected;
    internal void RestoreGold(int gold) => goldCollected = Mathf.Max(0, gold);
    internal int KeysNeededForMinigame => Mathf.Max(0, KeyCap - keysCollected);
    internal bool MinigameUnlocked { get; private set; }

    internal bool TryPayMinigame(int cost)
    {
        if (!MinigameUnlocked || keysCollected < 1 || cost < 1 || goldCollected < cost)
            return false;

        keysCollected--;
        goldCollected -= cost;
        return true;
    }
    private float keyNoticeUntil;
    private EnemyHealth displayedBoss;
    private float bossTrail;
    private GUIStyle bossHealthLabel;

    internal bool StarCollected { get; private set; }

    internal void Initialize(EnemySpawner enemySpawner, MapManager mapManager, WaveManager waveManager, GameManager gameManager)
    {
        spawner = enemySpawner;
        map = mapManager;
        waves = waveManager;
        game = gameManager;
        frames[(int)Kind.Key] = LoadFrames("key-glint", 72, 60, 60);
        frames[(int)Kind.Star] = LoadFrames("power-star", 88, 84, 48);
        frames[(int)Kind.Heart] = LoadFrames("heart-pickup", 56, 60, 36);
        frames[(int)Kind.Coin] = LoadFrames("coin-spin", 56, 56, 48);
        EnemyHealth.Defeated += OnEnemyDefeated;
        map.PlayerRelocated += ResetMap;
    }

    private static Sprite[] LoadFrames(string asset, int width, int height, int count)
    {
        Texture2D sheet = Resources.Load<Texture2D>("BalancingTestItems/" + asset);
        if (sheet == null)
        {
            Debug.LogError($"Missing BalancingTest pickup sprite sheet: {asset}.");
            return Array.Empty<Sprite>();
        }

        int columns = sheet.width / width;
        var sprites = new Sprite[count];
        for (int i = 0; i < count; i++)
        {
            int x = (i % columns) * width;
            int y = sheet.height - (i / columns + 1) * height;
            sprites[i] = Sprite.Create(sheet, new Rect(x, y, width, height),
                new Vector2(.5f, .5f), width, 0, SpriteMeshType.FullRect);
        }
        return sprites;
    }

    private void OnEnemyDefeated(EnemyHealth enemy)
    {
        if (!spawner.OwnsEnemy(enemy)) return;
        Vector2 position = enemy.transform.position;
        if (enemy.IsElite && map.CurrentSettings?.bossPhase?.bossPrefab != null && RollEliteKey())
        {
            keysDropped++;
            Spawn(Kind.Key, position);
        }

        float roll = UnityEngine.Random.value;
        if (roll < HeartChance && Count(Kind.Heart) < HeartCap) Spawn(Kind.Heart, position);
        else if (roll >= HeartChance && roll < HeartChance + CoinChance && Count(Kind.Coin) < CoinCap)
            Spawn(Kind.Coin, position);
    }

    private bool RollEliteKey()
    {
        int elitesLeft = KeyEliteWindow - defeatedKeyElites;
        int keysLeft = KeyCap - keysDropped;
        if (elitesLeft <= 0 || keysLeft <= 0) return false;

        defeatedKeyElites++;
        return UnityEngine.Random.Range(0, elitesLeft) < keysLeft;
    }

    internal void DropBossStar(Vector2 position) => Spawn(Kind.Star, position);

    private int Count(Kind kind)
    {
        int count = 0;
        foreach (Drop drop in drops)
            if (drop.Kind == kind) count++;
        return count;
    }

    private void Spawn(Kind kind, Vector2 position)
    {
        Sprite[] sprites = frames[(int)kind];
        var obj = new GameObject(kind.ToString() + " Pickup");
        obj.transform.SetParent(transform, true);
        obj.transform.position = position;
        var view = obj.AddComponent<SpriteRenderer>();
        if (sprites.Length > 0) view.sprite = sprites[0];
        view.sortingOrder = 20;
        obj.transform.localScale = Vector3.one * (kind == Kind.Star ? 2.7f : 2f);
        drops.Add(new Drop { Kind = kind, Origin = position, View = view, SpawnedAt = Time.time });
    }

    private void Update()
    {
        EnemyHealth boss = waves.ActiveBoss;
        float fill = BossFill(boss);
        if (displayedBoss != boss)
        {
            displayedBoss = boss;
            bossTrail = fill;
        }
        bossTrail = Mathf.Max(fill, Mathf.MoveTowards(bossTrail, fill, Time.deltaTime * .8f));

        PlayerHealth player = spawner.ActivePlayerHealth;
        bool canCollect = Time.timeScale > 0f && game.IsPlaying && player != null && player.CurrentHealth > 0;
        for (int i = drops.Count - 1; i >= 0; i--)
        {
            Drop drop = drops[i];
            float age = Time.time - drop.SpawnedAt;
            Sprite[] sprites = frames[(int)drop.Kind];
            if (sprites.Length > 0) drop.View.sprite = sprites[Mathf.FloorToInt(age * 18f) % sprites.Length];
            drop.View.transform.position = drop.Origin + Vector2.up * (.12f + .08f * Mathf.Sin(age * 4f));
            if (!canCollect || age < .2f ||
                ((Vector2)player.transform.position - drop.Origin).sqrMagnitude > PickupRange * PickupRange) continue;

            switch (drop.Kind)
            {
                case Kind.Key:
                    keysCollected++;
                    MinigameUnlocked |= keysCollected >= KeyCap;
                    keyNoticeUntil = Time.time + 2f;
                    break;
                case Kind.Star:
                    StarCollected = true;
                    break;
                case Kind.Coin:
                    goldCollected++;
                    goto case Kind.Heart;
                case Kind.Heart:
                    player.Heal(Mathf.CeilToInt(player.MaxHealth * HealFraction));
                    break;
            }

            Destroy(drop.View.gameObject);
            drops.RemoveAt(i);
        }
    }

    private void ResetMap(Vector3 _)
    {
        foreach (Drop drop in drops) Destroy(drop.View.gameObject);
        drops.Clear();
        keysDropped = keysCollected = defeatedKeyElites = 0;
        MinigameUnlocked = false;
        keyNoticeUntil = 0f;
        StarCollected = false;
    }

    private static float BossFill(EnemyHealth boss) => boss != null
        ? (float)boss.RemainingEncounterHealth / Mathf.Max(1, boss.TotalEncounterHealth) : 0f;

    private void OnGUI()
    {
        if (waves == null || game == null || !game.IsPlaying) return;

        if (map.CurrentSettings?.bossPhase?.bossPrefab != null)
            GUI.Box(new Rect(Screen.width - 160f, 8f, 148f, 26f), $"Chìa khóa {keysCollected}/{KeyCap}");
        GUI.Box(new Rect(Screen.width - 160f, 37f, 148f, 26f), $"Vàng {goldCollected}");
        if (Time.time < keyNoticeUntil)
            GUI.Box(new Rect(Screen.width - 205f, 66f, 193f, 28f), $"Đã nhặt chìa · {keysCollected}/{KeyCap}");

        EnemyHealth boss = waves.ActiveBoss;
        if (!waves.IsBossPhase || (boss == null && !waves.BossDefeated)) return;

        float width = Mathf.Min(300f, Screen.width * .36f);
        const float top = 8f;
        var bar = new Rect((Screen.width - width) * .5f, top + 19f, width, 13f);
        if (boss == null || boss.CurrentHealth <= 0)
        {
            GUI.Box(new Rect(bar.x, bar.y, bar.width, 30f), "Đã hạ boss · Nhặt ngôi sao để qua màn");
            return;
        }

        string title = boss.name.Replace("(Clone)", "").Replace("Boss", "").Replace("LavaGolem", "Lava Golem");
        GUI.Box(new Rect(bar.x, top, bar.width, 19f), title);
        DrawRect(bar, new Color(.23f, .17f, .27f));
        var fill = new Rect(bar.x + 2f, bar.y + 2f, bar.width - 4f, bar.height - 4f);
        float hpWidth = fill.width * BossFill(boss);
        float trailWidth = fill.width * bossTrail;
        DrawRect(fill, new Color(.10f, .065f, .13f));
        DrawRect(new Rect(fill.x, fill.y, trailWidth, fill.height), new Color(1f, .59f, .22f));
        DrawRect(new Rect(fill.x, fill.y, hpWidth, fill.height), new Color(.76f, .15f, .21f));
        DrawRect(new Rect(fill.x, fill.y + 1f, hpWidth, 2f), new Color(1f, .43f, .39f));
        for (int i = 1; i < 10; i++)
            DrawRect(new Rect(fill.x + fill.width * i / 10f, fill.y, 1f, fill.height), new Color(.10f, .065f, .13f, .45f));
        if (trailWidth - hpWidth > 2f)
            DrawRect(new Rect(fill.x + hpWidth, fill.y, 2f, fill.height), new Color(1f, .93f, .82f));
        bossHealthLabel ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 10 };
        GUI.Label(bar, $"{boss.RemainingEncounterHealth} / {boss.TotalEncounterHealth} HP", bossHealthLabel);
    }

    private static void DrawRect(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private void OnDestroy()
    {
        EnemyHealth.Defeated -= OnEnemyDefeated;
        if (map != null) map.PlayerRelocated -= ResetMap;
        foreach (Sprite[] set in frames)
            if (set != null)
                foreach (Sprite sprite in set) Destroy(sprite);
    }
}
