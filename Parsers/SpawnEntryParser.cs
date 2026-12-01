using Allumeria.Biomes;
using Allumeria.EntitySystem.Spawning;
using Allumeria.Items.LootTables;

internal class ExportedSpawnEntry : Dictionary<string, object?>
{
    public string Id => (string)this["id"]!;

    public ExportedSpawnEntry(SpawnEntry spawn, string id)
    {
        this["id"] = id;

        var entry = ResolveSpawnEntry(spawn);
        if (entry.Count == 0)
            this["entries"] = Array.Empty<object>();
        else
            foreach (var kvp in entry)
                this[kvp.Key] = kvp.Value;
    }

    private static Dictionary<string, object?> ResolveSpawnEntry(SpawnEntry entry)
    {
        var dict = new Dictionary<string, object?>();

        if (entry.childEntries.Count == 1)
            dict = ResolveSpawnEntry(entry.childEntries[0]);

        switch (entry)
        {
            case SpawnMonster spawnMonster:
            {
                if (Reflection.GetPrivate<Type>(spawnMonster, "entityType", out var entityType))
                    dict["entity"] = entityType.Name;

                if (
                    Reflection.GetPrivate<LootDescription>(
                        spawnMonster,
                        "overrideLoot",
                        out var lootDescription
                    )
                )
                    if (Reflection.GetPrivate<string>(lootDescription, "strID", out var lootStrId))
                        dict["loot"] = lootStrId;

                break;
            }
            case SpawnCheckBiome checkBiome:
            {
                if (!Reflection.GetPrivate<WorldBiome>(checkBiome, "checkBiome", out var biome))
                    throw new InvalidOperationException(
                        "Could not read the biome from SpawnCheckBiome."
                    );

                dict["biome"] = biome.stringID;
                break;
            }
            case SpawnChoose:
            case SpawnWeightedChoose:
            {
                dict["oneOf"] = true;
                break;
            }
        }

        if (entry.weight != 1)
            dict["weight"] = entry.weight;

        if (entry.childEntries.Count > 1)
            dict["entries"] = entry.childEntries.Select(ResolveSpawnEntry).ToList();

        return dict;
    }
}

internal static class SpawnEntryParser
{
    public static Dictionary<SpawnEntry, ExportedSpawnEntry> entries = [];

    public static Dictionary<SpawnEntry, ExportedSpawnEntry> Parse()
    {
        var spawnMap = Reflection.BuildStaticInstanceNameMap<SpawnEntry, SpawnDefinition>();

        foreach (var (entry, id) in spawnMap)
            entries[entry] = new ExportedSpawnEntry(entry, id);

        return entries;
    }
}
