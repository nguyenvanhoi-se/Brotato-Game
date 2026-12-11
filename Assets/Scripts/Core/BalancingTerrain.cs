using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class BalancingTerrain : MonoBehaviour
{
    private const float LavaTickSeconds = 1f;
    private const int LavaDamage = 8;
    private const float SnowSpeed = .7f;
    private readonly List<Vector2> moonSpawns = new List<Vector2>();
    private readonly List<SpriteRenderer> lava = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> snow = new List<SpriteRenderer>();
    private readonly Dictionary<string, byte[]> masks = new Dictionary<string, byte[]>();
    private MapManager map;
    private EnemySpawner spawner;
    private GameManager game;
    private PlayerHealth affectedPlayer;
    private float nextLavaTick;
    private int lastMap = -1;

    internal void Initialize(MapManager mapManager, EnemySpawner enemySpawner, GameManager manager)
    {
        map = mapManager;
        spawner = enemySpawner;
        game = manager;
        TextAsset data = Resources.Load<TextAsset>("BalancingTerrainMasks");
        if (data != null)
            foreach (string row in data.text.Split('\n'))
            {
                string line = row.Trim();
                int split = line.IndexOf(' ');
                if (split > 0) masks.Add(line.Substring(0, split), Convert.FromBase64String(line.Substring(split + 1)));
            }

        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            if (root.name != "RobodenMaps") continue;
            foreach (SpriteRenderer view in root.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (view.sprite == null) continue;
                if (view.name.StartsWith("Moon_oil_", StringComparison.Ordinal) ||
                    (view.name.StartsWith("Moon_landcrack_", StringComparison.Ordinal) &&
                     view.sprite.name == "landcrack_0"))
                    moonSpawns.Add(view.bounds.center);
                else if (view.name.StartsWith("Inferno_lava", StringComparison.Ordinal)) lava.Add(view);
                else if (view.name.StartsWith("Tundra_snowpile", StringComparison.Ordinal)) snow.Add(view);
            }
        }
    }

    internal bool HasMapBoss => map != null && map.CurrentSettings?.bossPhase?.bossPrefab != null;
    internal bool HasMoonSpawns => map != null && map.CurrentSettings?.biomeName == "Moon" && moonSpawns.Count > 0;

    internal bool TryMoonSpawn(out Vector2 point)
    {
        point = default;
        if (!HasMoonSpawns)
            return false;
        point = moonSpawns[UnityEngine.Random.Range(0, moonSpawns.Count)];
        return true;
    }

    private void Update()
    {
        if (map == null || !game.IsPlaying || Time.timeScale <= 0f) return;
        PlayerHealth player = spawner.ActivePlayerHealth;
        if (player != affectedPlayer || lastMap != map.CurrentMap)
        {
            if (affectedPlayer != null) affectedPlayer.TerrainMoveMultiplier = 1f;
            affectedPlayer = player;
            lastMap = map.CurrentMap;
            nextLavaTick = 0f;
        }
        if (player == null || player.CurrentHealth <= 0) return;

        Vector2 feet = player.transform.position;
        string biome = map.CurrentSettings.biomeName;
        player.TerrainMoveMultiplier = biome == "Tundra" && OnTerrain(snow, feet) ? SnowSpeed : 1f;
        if (biome == "Inferno" && Time.time >= nextLavaTick && OnTerrain(lava, feet))
        {
            nextLavaTick = Time.time + LavaTickSeconds;
            player.TakeDamage(LavaDamage);
        }
    }

    private bool OnTerrain(List<SpriteRenderer> views, Vector2 point)
    {
        foreach (SpriteRenderer view in views)
        {
            if (!view.bounds.Contains(new Vector3(point.x, point.y, view.bounds.center.z))) continue;
            Sprite sprite = view.sprite;
            if (!masks.TryGetValue(sprite.name, out byte[] mask)) continue;
            Vector2 local = view.transform.InverseTransformPoint(point);
            if (view.flipX) local.x = -local.x;
            if (view.flipY) local.y = -local.y;
            Vector2 pixel = local * sprite.pixelsPerUnit + sprite.pivot;
            int x = Mathf.FloorToInt(pixel.x);
            int y = Mathf.FloorToInt(pixel.y);
            int width = (int)sprite.rect.width;
            int height = (int)sprite.rect.height;
            if (x < 0 || x >= width || y < 0 || y >= height) continue;
            int bit = (height - 1 - y) * width + x;
            if ((uint)(bit >> 3) < (uint)mask.Length && (mask[bit >> 3] & (1 << (bit & 7))) != 0) return true;
        }
        return false;
    }

    private void OnDestroy()
    {
        if (affectedPlayer != null) affectedPlayer.TerrainMoveMultiplier = 1f;
    }
}

