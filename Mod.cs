using System.Diagnostics;
using Allumeria;
using Ignitron.Aluminium.Events;
using Ignitron.Loader;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;

namespace Exporter;

public sealed class Mod : IModEntrypoint
{
    public void Main(ModBox box)
    {
        ClientLoopEvents.LoadedThreaded += _ => Parse();
    }

    public static void Log(string message) => Logger.Info($"[Exporter] {message}");

    public static int Parse()
    {
        var totalStopwatch = Stopwatch.StartNew();

        var assetsRoot = Path.Combine("res");
        var outputAssetsRoot = Environment.GetEnvironmentVariable("EXPORTER_ASSETS_PATH")
            is { Length: > 0 } a
            ? a
            : Path.Combine("export", "assets");
        var outputDataRoot = Environment.GetEnvironmentVariable("EXPORTER_DATA_PATH")
            is { Length: > 0 } d
            ? d
            : Path.Combine("export", "data");

        Log("Starting exporter...");
        Log($"Output Assets: {outputAssetsRoot}");
        Log($"Output Data: {outputDataRoot}");
        Log($"Assets: {assetsRoot}");

        Log("[1/5] Preparing output directory...");

        Log("[2/5] Parsing source data...");
        var items = ExporterUtils.RunWithProgress(
            "Parsing items",
            () => ItemParser.Parse(),
            result => $"{result.Count} records"
        );
        var fluids = ExporterUtils.RunWithProgress(
            "Parsing fluids",
            () => FluidParser.Parse(),
            result => $"{result.Count} records"
        );
        var catalogues = ExporterUtils.RunWithProgress(
            "Parsing catalogues",
            () => CatalogueParser.Parse(),
            result => $"{result.Count} records"
        );
        var craftingRecipes = ExporterUtils.RunWithProgress(
            "Parsing crafting recipes",
            () => CraftingRecipeParser.Parse(),
            result => $"{result.Count} records"
        );
        var recipeAliases = ExporterUtils.RunWithProgress(
            "Parsing recipe aliases",
            () => RecipeAliasParser.Parse(),
            result => $"{result.Count} records"
        );
        var entities = ExporterUtils.RunWithProgress(
            "Parsing entities",
            () => EntityParser.Parse(),
            result => $"{result.Count} records"
        );
        var lootDescriptions = ExporterUtils.RunWithProgress(
            "Parsing loot descriptions",
            () => LootDescriptionParser.Parse(),
            result => $"{result.Count} records"
        );
        var spawnEntries = ExporterUtils.RunWithProgress(
            "Parsing spawn entries",
            () => SpawnEntryParser.Parse(),
            result => $"{result.Count} records"
        );
        var effects = ExporterUtils.RunWithProgress(
            "Parsing effects",
            () => EffectParser.Parse(),
            result => $"{result.Count} records"
        );
        var itemTags = ExporterUtils.RunWithProgress(
            "Parsing item tags",
            () => ItemTagParser.Parse(),
            result => $"{result.Count} records"
        );
        var blockMaterials = ExporterUtils.RunWithProgress(
            "Parsing block materials",
            () => BlockMaterialParser.Parse(),
            result => $"{result.Count} records"
        );
        var structureBuilders = ExporterUtils.RunWithProgress(
            "Parsing structure builders",
            () => StructureBuilderParser.Parse(),
            result => $"{result.Count} records"
        );
        var blockModels = ExporterUtils.RunWithProgress(
            "Parsing block models",
            () => BlockModelParser.Parse(),
            result => $"{result.Count} records"
        );
        var blocks = ExporterUtils.RunWithProgress(
            "Parsing blocks",
            () => BlockParser.Parse(),
            result => $"{result.Count} blocks"
        );
        var comfortRequirements = ExporterUtils.RunWithProgress(
            "Parsing comfort requirements",
            () => ComfortRequirementParser.Parse(),
            result => $"{result.Count} records"
        );
        var npcData = ExporterUtils.RunWithProgress(
            "Parsing NPC data",
            () => NPCDataParser.Parse(),
            result => $"{result.Count} records"
        );

        BlockModelParser.Cleanup();

        Log("[3/5] Exporting textures...");
        var uiTextureAtlas = new Dictionary<
            string,
            (int X, int Y, int Width, int Height, string Type)
        >(StringComparer.Ordinal)
        {
            ["btn"] = (0, 0, 16, 16, "ui"),
            ["btn_hover"] = (16, 0, 16, 16, "ui"),
            ["btn_pressed"] = (32, 0, 16, 16, "ui"),
            ["btn_purple"] = (80, 0, 16, 16, "ui"),
            ["btn_pink"] = (96, 0, 16, 16, "ui"),
            ["btn_dark"] = (112, 0, 16, 16, "ui"),
            ["btn_teal"] = (128, 0, 16, 16, "ui"),
            ["btn_orange"] = (144, 0, 16, 16, "ui"),
            ["btn_red"] = (256, 0, 16, 16, "ui"),
            ["btn_active"] = (416, 0, 16, 16, "ui"),
            ["btn_positive"] = (496, 0, 16, 16, "ui"),
            ["btn_negative"] = (480, 0, 16, 16, "ui"),
            ["hover"] = (384, 16, 16, 16, "ui"),
            ["panel"] = (400, 0, 16, 16, "ui"),
            ["card"] = (512, 0, 16, 16, "ui"),
            ["card_hover"] = (528, 0, 16, 16, "ui"),
            ["card_pressed"] = (544, 0, 16, 16, "ui"),
            ["card_negative"] = (576, 0, 16, 16, "ui"),
            ["ingredients"] = (48, 48, 16, 16, "ui"),
            ["ribbon"] = (80, 48, 16, 16, "ui"),
            ["dialog_rarity_0"] = (0, 96, 16, 16, "ui"),
            ["dialog_rarity_1"] = (16, 96, 16, 16, "ui"),
            ["dialog_rarity_2"] = (32, 96, 16, 16, "ui"),
            ["dialog_rarity_3"] = (48, 96, 16, 16, "ui"),
            ["dialog_rarity_4"] = (64, 96, 16, 16, "ui"),
            ["dialog_rarity_5"] = (80, 96, 16, 16, "ui"),
            ["dialog_rarity_6"] = (96, 96, 16, 16, "ui"),
            ["dialog_positive"] = (112, 96, 16, 16, "ui"),
            ["dialog"] = (128, 96, 16, 16, "ui"),
            ["dialog_negative"] = (144, 96, 16, 16, "ui"),
            ["input"] = (336, 16, 16, 16, "ui"),
            ["input_hover"] = (352, 16, 16, 16, "ui"),
            ["input_active"] = (368, 16, 16, 16, "ui"),
            ["scroll_thumb"] = (96, 16, 16, 16, "ui"),
            ["scroll_track"] = (112, 16, 16, 16, "ui"),
            ["option_entry"] = (384, 16, 16, 16, "ui"),
            ["hotkey"] = (50, 962, 11, 11, "ui"),
            ["slot"] = (191, 47, 18, 18, "ui"),
            ["slot_hover"] = (223, 47, 18, 18, "ui"),
            ["slot_favourite"] = (255, 95, 18, 18, "icons"),
            ["slot_helmet"] = (0, 256, 16, 16, "icons"),
            ["slot_chestplate"] = (16, 256, 16, 16, "icons"),
            ["slot_greaves"] = (32, 256, 16, 16, "icons"),
            ["slot_trinket"] = (48, 256, 16, 16, "icons"),
            ["slot_ammo"] = (64, 256, 16, 16, "icons"),
            ["slot_trash"] = (80, 256, 16, 16, "icons"),
            ["slot_sell"] = (96, 256, 16, 16, "icons"),
            ["slot_currency"] = (96, 256, 16, 16, "icons"),
            ["effect_buff"] = (0, 384, 18, 18, "icons"),
            ["effect_neutral"] = (32, 384, 18, 18, "icons"),
            ["effect_debuff"] = (64, 384, 18, 18, "icons"),
            ["small_heart"] = (24, 144, 7, 7, "icons"),
            ["small_energy"] = (32, 144, 7, 7, "icons"),
            ["small_defence"] = (40, 144, 7, 7, "icons"),
            ["small_coin"] = (79, 288, 7, 7, "icons"),
            ["heart_quarter"] = (2, 66, 11, 10, "icons"),
            ["heart_half"] = (18, 66, 11, 10, "icons"),
            ["heart_three_quarters"] = (34, 66, 11, 10, "icons"),
            ["heart_full"] = (50, 66, 11, 10, "icons"),
            ["heart_empty"] = (66, 66, 11, 10, "icons"),
            ["category_blocks"] = (21, 336, 6, 6, "icons"),
            ["category_tools"] = (37, 336, 6, 6, "icons"),
            ["category_technical"] = (53, 336, 6, 6, "icons"),
            ["category_weapons"] = (69, 336, 6, 6, "icons"),
            ["category_natural"] = (85, 336, 6, 6, "icons"),
            ["category_items"] = (101, 336, 6, 6, "icons"),
            ["category_decoration"] = (165, 336, 6, 6, "icons"),
            ["corner_stairs"] = (128, 224, 16, 16, "icons"),
            ["npc_head"] = (656, 192, 16, 16, "icons"),
            ["menu_alert"] = (0, 304, 16, 16, "icons"),
            ["menu_save"] = (16, 304, 16, 16, "icons"),
            ["menu_save_check"] = (32, 304, 16, 16, "icons"),
            ["menu_check"] = (48, 304, 16, 16, "icons"),
            ["menu_cancel"] = (64, 304, 16, 16, "icons"),
            ["menu_help"] = (160, 304, 16, 16, "icons"),
            ["menu_screen"] = (576, 96, 16, 16, "icons"),
            ["menu_back"] = (656, 16, 16, 16, "icons"),
            ["menu_sound"] = (688, 32, 16, 16, "icons"),
            ["menu_hotkeys"] = (688, 48, 16, 16, "icons"),
            ["icon_cross"] = (16, 240, 11, 11, "icons"),
            ["icon_favourite"] = (64, 240, 11, 11, "icons"),
            ["icon_bin"] = (80, 240, 11, 11, "icons"),
            ["icon_menu"] = (96, 240, 11, 11, "icons"),
            ["icon_plus"] = (112, 240, 11, 11, "icons"),
            ["icon_minus"] = (128, 240, 11, 11, "icons"),
            ["icon_up"] = (144, 240, 11, 11, "icons"),
            ["icon_down"] = (160, 240, 11, 11, "icons"),
            ["icon_cloud"] = (176, 240, 11, 11, "icons"),
        };

        foreach (var effect in effects.Values)
        {
            if (effect.TextureX is null || effect.TextureY is null)
                continue;

            var effectTextureName = $"{effect.TextureX}x{effect.TextureY}";
            uiTextureAtlas[effectTextureName] = (
                effect.TextureX.Value,
                effect.TextureY.Value,
                16,
                16,
                "effects"
            );
        }

        foreach (var itemTag in itemTags.Values)
        {
            if (itemTag.IconX is null || itemTag.IconY is null)
                continue;

            var tagTextureName = $"{itemTag.IconX}x{itemTag.IconY}";
            uiTextureAtlas[tagTextureName] = (
                itemTag.IconX.Value,
                itemTag.IconY.Value,
                8,
                8,
                "item_tags"
            );
        }

        if (Directory.Exists(outputAssetsRoot))
            Directory.Delete(outputAssetsRoot, recursive: true);
        Directory.CreateDirectory(outputAssetsRoot);

        if (Directory.Exists(outputDataRoot))
            Directory.Delete(outputDataRoot, recursive: true);
        Directory.CreateDirectory(outputDataRoot);

        var copiedItemTextures = ExporterUtils.RunWithProgress(
            "Converting item textures to WEBP",
            () =>
                TextureExportUtils.CopyTexturesById(
                    textureIds: ItemParser
                        .entries.Values.Select(entry => entry.Sprite)
                        .Where(sprite => !string.IsNullOrWhiteSpace(sprite))
                        .Select(sprite => sprite!)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Concat(["missing"]),
                    sourceDirectory: Path.Combine(assetsRoot, "textures", "atlas", "items"),
                    destinationDirectory: Path.Combine(outputAssetsRoot, "items")
                ),
            result => $"{result} copied"
        );
        var copiedBlockTextures = ExporterUtils.RunWithProgress(
            "Converting block textures to WEBP",
            () =>
                TextureExportUtils.CopyTexturesById(
                    textureIds: BlockParser
                        .entries.Values.SelectMany(entry => entry.Textures ?? [])
                        .Distinct(StringComparer.OrdinalIgnoreCase),
                    sourceDirectory: Path.Combine(assetsRoot, "textures", "atlas", "blocks"),
                    destinationDirectory: Path.Combine(outputAssetsRoot, "blocks")
                ),
            result => $"{result} copied"
        );
        var slicedUiTextures = ExporterUtils.RunWithProgress(
            "Slicing UI atlas textures to WEBP",
            () =>
                TextureExportUtils.SliceTextureAtlasToWebp(
                    sourcePath: Path.Combine(assetsRoot, "textures", "ui.png"),
                    destinationDirectory: Path.Combine(outputAssetsRoot),
                    regions: uiTextureAtlas
                ),
            result => $"{result} sliced"
        );

        ExporterUtils.RunWithProgress(
            "Exporting entity models and textures",
            () =>
                CopyEntityModelsAndTextures(assetsRoot, outputAssetsRoot, ExtractModelTextureIds()),
            result => $"{result.models} models, {result.textures} textures"
        );

        var summary = new
        {
            generatedAtUtc = DateTimeOffset.UtcNow,
            gameVersion = Game.FULL_VERSION.Split('/')[0], // Remove ignitron version suffix
            itemCount = items.Count,
            catalogueCount = catalogues.Count,
            craftingRecipeCount = craftingRecipes.Count,
            recipeAliasCount = recipeAliases.Count,
            blockCount = blocks.Count,
            entityCount = entities.Count,
            lootDescriptionCount = lootDescriptions.Count,
            spawnEntryCount = spawnEntries.Count,
            effectCount = effects.Count,
            itemTagCount = itemTags.Count,
            fluidCount = fluids.Count,
            blockMaterialCount = blockMaterials.Count,
            structureBuilderCount = structureBuilders.Count,
            blockModelCount = blockModels.Count,
            comfortRequirementCount = comfortRequirements.Count,
            npcDataCount = npcData.Count,
        };

        Log("[4/5] Parsing and writing translations...");

        var parsedTranslationsCount = ExporterUtils.RunWithProgress(
            "Parsing translations",
            () =>
                ExporterUtils.ParseTranslationsToJson(
                    Path.Combine(assetsRoot, "translations", "en-AU", "keys.txt"),
                    Path.Combine(outputDataRoot, "translations.json")
                ),
            result => result.HasValue ? $"{result.Value} records" : "source not found"
        );

        Log("[5/5] Writing JSON files...");
        ExporterUtils.NormalizeMissingSprites(
            items.Values,
            Path.Combine(assetsRoot, "textures", "atlas", "items"),
            "missing"
        );
        ExporterUtils.RunActionWithProgress(
            "Writing items.json",
            () => ExporterUtils.WriteJson(Path.Combine(outputDataRoot, "items.json"), items.Values)
        );
        ExporterUtils.RunActionWithProgress(
            "Writing fluids.json",
            () => ExporterUtils.WriteJson(Path.Combine(outputDataRoot, "fluids.json"), fluids.Values)
        );
        ExporterUtils.RunActionWithProgress(
            "Writing crafting_recipes.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "crafting_recipes.json"),
                    craftingRecipes.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing catalogues.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "catalogues.json"),
                    catalogues.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing recipe_aliases.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "recipe_aliases.json"),
                    recipeAliases.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing blocks.json",
            () =>
                ExporterUtils.WriteJson(Path.Combine(outputDataRoot, "blocks.json"), blocks.Values)
        );
        ExporterUtils.RunActionWithProgress(
            "Writing entities.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "entities.json"),
                    entities.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing loot_descriptions.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "loot_descriptions.json"),
                    lootDescriptions.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing spawn_entries.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "spawn_entries.json"),
                    spawnEntries.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing effects.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "effects.json"),
                    effects.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing item_tags.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "item_tags.json"),
                    itemTags.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing block_materials.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "block_materials.json"),
                    blockMaterials.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing structure_builders.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "structure_builders.json"),
                    structureBuilders.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing block_models.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "block_models.json"),
                    blockModels.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing comfort_requirements.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "comfort_requirements.json"),
                    comfortRequirements.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing npc_data.json",
            () =>
                ExporterUtils.WriteJson(
                    Path.Combine(outputDataRoot, "npc_data.json"),
                    npcData.Values
                )
        );
        ExporterUtils.RunActionWithProgress(
            "Writing summary.json",
            () => ExporterUtils.WriteJson(Path.Combine(outputDataRoot, "summary.json"), summary)
        );

        totalStopwatch.Stop();

        Log($"Export complete. Wrote JSON files to: {outputDataRoot}");
        Log(
            $"Items: {items.Count}, Fluids: {fluids.Count}, Catalogues: {catalogues.Count}, CraftingRecipes: {craftingRecipes.Count}, RecipeAliases: {recipeAliases.Count}, Blocks: {blocks.Count}, Entities: {entities.Count}, LootDescriptions: {lootDescriptions.Count}, SpawnEntries: {spawnEntries.Count}, Effects: {effects.Count}, ItemTags: {itemTags.Count}, BlockMaterials: {blockMaterials.Count}, StructureBuilders: {structureBuilders.Count}, BlockModels: {blockModels.Count} ComfortRequirements: {comfortRequirements.Count}, NPCData: {npcData.Count}"
        );
        Log($"Converted item textures to WEBP: {copiedItemTextures}");
        Log($"Converted block textures to WEBP: {copiedBlockTextures}");
        Log(
            $"Sliced UI atlas textures to WEBP: {string.Join(", ", slicedUiTextures.Select(kv => $"{kv.Key}: {kv.Value}"))}"
        );
        if (parsedTranslationsCount.HasValue)
            Log($"Parsed translations: {parsedTranslationsCount.Value}");
        else
            Log($"Skipped translations parse (not found)");
        Log($"Total time: {totalStopwatch.Elapsed.TotalSeconds:F2}s");

        return 0;
    }

    static IEnumerable<(string model, string texture)> ExtractModelTextureIds()
    {
        // Extract from entities
        foreach (var entity in EntityParser.entries.Values)
            if (
                !string.IsNullOrWhiteSpace(entity.Model)
                && !string.IsNullOrWhiteSpace(entity.Texture)
            )
                yield return (entity.Model, entity.Texture);

        // Extract from items
        foreach (var item in ItemParser.entries.Values)
            if (!string.IsNullOrWhiteSpace(item.Model) && !string.IsNullOrWhiteSpace(item.Texture))
                yield return (item.Model, item.Texture);

        // Extract from item projectiles
        foreach (var item in ItemParser.entries.Values)
            if (
                !string.IsNullOrWhiteSpace(item.ProjectileModel)
                && !string.IsNullOrWhiteSpace(item.ProjectileTexture)
            )
                yield return (item.ProjectileModel, item.ProjectileTexture);
    }

    static (int models, int textures) CopyEntityModelsAndTextures(
        string assetsRoot,
        string outputAssetsRoot,
        IEnumerable<(string model, string texture)> assetIds
    )
    {
        var modelsCopied = 0;
        var texturesCopied = 0;
        var processedModels = new HashSet<string>();
        var processedTextures = new HashSet<string>();
        var assetIdsList = assetIds.ToList(); // Materialize to allow multiple passes

        // Copy all models
        foreach (var (model, texture) in assetIdsList)
        {
            if (!string.IsNullOrWhiteSpace(model) && processedModels.Add(model))
                modelsCopied += CopyModelFile(model, assetsRoot, outputAssetsRoot);
        }

        // Copy all textures (including those that might share names with models)
        foreach (var (model, texture) in assetIdsList)
        {
            if (!string.IsNullOrWhiteSpace(texture) && processedTextures.Add(texture))
                texturesCopied += CopyTextureFile(texture, assetsRoot, outputAssetsRoot);
        }

        return (modelsCopied, texturesCopied);
    }

    static int CopyModelFile(string assetId, string assetsRoot, string outputAssetsRoot)
    {
        var parts = assetId.Split('.');
        if (parts.Length < 2)
            return 0;

        var folder = parts[0];
        var filename = string.Join(".", parts.Skip(1));

        var sourceFile = Path.Combine(assetsRoot, "models", folder, filename + ".json");
        if (!File.Exists(sourceFile))
            return 0;

        var outputDir = Path.Combine(outputAssetsRoot, "models", folder);
        Directory.CreateDirectory(outputDir);

        var outputFile = Path.Combine(outputDir, filename + ".json");
        File.Copy(sourceFile, outputFile, overwrite: true);

        return 1;
    }

    static int CopyTextureFile(string assetId, string assetsRoot, string outputAssetsRoot)
    {
        var parts = assetId.Split('.');

        string? folder;
        string filename;

        if (parts.Length >= 2)
        {
            folder = parts[0];
            filename = string.Join(".", parts.Skip(1));
        }
        else
        {
            folder = null;
            filename = assetId;
        }

        // Try different possible locations for texture files
        string[] possiblePaths = folder is not null
            ?
            [
                // Standard location: textures/entity/creature.png
                Path.Combine(assetsRoot, "textures", folder, filename + ".png"),
                // Atlas location: textures/atlas/items/basketball.png
                Path.Combine(assetsRoot, "textures", "atlas", folder, filename + ".png"),
            ]
            :
            [
                // No subfolder: texture lives directly in textures/
                Path.Combine(assetsRoot, "textures", filename + ".png"),
            ];

        string? sourceFile = null;
        foreach (var path in possiblePaths)
        {
            if (File.Exists(path))
            {
                sourceFile = path;
                break;
            }
        }

        if (sourceFile == null)
            return 0;

        try
        {
            // Determine output folder based on source location
            var outputDir = folder is not null
                ? (
                    sourceFile.Contains("atlas")
                        ? Path.Combine(outputAssetsRoot, "textures", "atlas", folder)
                        : Path.Combine(outputAssetsRoot, "textures", folder)
                )
                : Path.Combine(outputAssetsRoot, "textures");

            Directory.CreateDirectory(outputDir);

            var outputFile = Path.Combine(outputDir, filename + ".webp");
            using var image = Image.Load(sourceFile);
            image.Save(outputFile, new WebpEncoder());

            return 1;
        }
        catch (Exception ex)
        {
            Log($"[ERROR] Failed to convert texture {assetId}: {ex.Message}");
            return 0;
        }
    }
}
