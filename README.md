# Allumeria Exporter

> **WARNING!** This mod is not intended to be used as part of the game itself, but rather as a tool for extracting and exporting game data and assets. It will slow down the game startup and may cause unexpected issues. Do not include it in your regular game setup.

Allumeria Exporter is an Allumeria mod that exports the game data as structured JSON and WEBP assets for downstream use.

The exported data and assets are used by the Next.js Allumeria DB site: [Haaxor1689/allumeria-db](https://github.com/Haaxor1689/allumeria-db).

## Run the exporter

Run from the repository root:

```powershell
./Run.ps1
```

This will export the game data into the default `export/data` and `export/assets` directories inside the game directory.

You can override these defaults using the `--out-data` and `--out-assets` command-line arguments or the `EXPORTER_DATA_PATH` and `EXPORTER_ASSETS_PATH` environment variables.

```powershell
./Run.ps1 --out-data C:\Projects\_Allumeria\allumeria-db\src\data --out-assets C:\Projects\_Allumeria\allumeria-db\public\assets
```

## Outputs

Data files (in your `--out-data` directory):

- `block_materials.json`
- `block_models.json`
- `blocks.json`
- `crafting_recipes.json`
- `catalogues.json`
- `comfort_requirements.json`
- `effects.json`
- `entities.json`
- `item_tags.json`
- `items.json`
- `loot_descriptions.json`
- `npc_data.json`
- `recipe_aliases.json`
- `spawn_entries.json`
- `structure_builders.json`
- `summary.json`
- `translations.json`

Asset outputs (under your `--out-assets` directory):

- `blocks/` (converted block textures, WEBP)
- `effects/` (effect atlas slices, WEBP)
- `item_tags/` (item tag icon slices, WEBP)
- `items/` (converted item textures, WEBP)
- `models/*/` (copied model JSON organized by model id prefix)
- `textures/*/` (converted textures to WEBP)
- `ui/` (UI atlas slices, WEBP)

## TODO

- refactor asset exporting to use in-game textures and translations
- refactor export shape to match the datapacks mod
- implement exporting for Atmosphere, WorldBiome, BlockEntity, FluidModel, StructureBuilder, PlayerPermission, InputChannel, ItemCategory, IPacket, ParticleBehaviour, SettingsCategory, SettingsEntry, Achievement, GuideTask, FishBehaviour
