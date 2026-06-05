using System.Collections.Immutable;
using System.Reflection;
using Bifrost.Cooked;
using Bifrost.LocalizationData;
using ItemsAPI.Descriptors;
using ItemsAPI.Helpers;
using UnityEngine;

namespace ItemsAPI.Builders
{
    /// <summary>
    /// Builder for items.
    /// </summary>
    public static class ItemBuilder
    {
        private static MMSpriteTable iconSpriteTable;
        private static MMLootingObjectTable lootingObjectTable;
        private static DataManager dataManager;
        private static readonly Dictionary<string, AssetBundle> assets = [];
        private static readonly List<ItemDescriptor> items = [];

        private static int GetNewItemMasterId()
        {
            if (dataManager == null || dataManager.ExcelDataManager == null)
                throw new NullReferenceException("DataManager / ExcelDataManager not ready.");
            return dataManager.ExcelDataManager.ItemInfoDict.Keys.Max() + 1;
        }

        /// <summary>
        /// List of registered items built or to be built.
        /// </summary>
        public static ItemDescriptor[] Items { get { return [.. items]; } }

        /// <summary>
        /// Initialize required objects for loot items builder.
        /// </summary>
        /// <exception cref="NullReferenceException">Thrown if a required object is not ready yet.</exception>
        public static void Initialize()
        {
            object tableManager = ReflectionTools.GetFieldOrProperty(Hub.s, "<tableman>k__BackingField") ?? throw new NullReferenceException("TableManager not ready.");
            iconSpriteTable = ReflectionTools.GetFieldOrProperty<MMSpriteTable>(tableManager, "iconSprite") ?? throw new NullReferenceException("Icon Sprite Table not ready.");
            lootingObjectTable = ReflectionTools.GetFieldOrProperty<MMLootingObjectTable>(tableManager, "lootingObject") ?? throw new NullReferenceException("Looting Object Table not ready.");
            dataManager = ReflectionTools.GetFieldOrProperty<DataManager>(Hub.s, "<dataman>k__BackingField") ?? throw new NullReferenceException("DataManager not ready.");
            if (dataManager.ExcelDataManager == null)
                throw new NullReferenceException("ExcelDataManager not ready.");
        }

        /// <summary>
        /// Register an asset bundle to allow its assets to be used for an item.
        /// </summary>
        /// <param name="bundle">The asset bundle.</param>
        public static void RegisterAssetBundle(AssetBundle bundle)
        {
            foreach (string key in bundle.GetAllAssetNames())
                assets.Add(key, bundle);
        }
        /// <summary>
        /// Register an item to be build with a ItemDescriptor.
        /// </summary>
        /// <param name="itemDescriptor">The item descriptor.</param>
        /// <returns>The registered loot item descriptor.</returns>
        public static ItemDescriptor RegisterItem(ItemDescriptor itemDescriptor)
        {
            items.Add(itemDescriptor);
            return itemDescriptor;
        }

        /// <summary>
        /// Build all previously registered items.
        /// </summary>
        /// <returns>A list of registered item IDs.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if an asset could not be loaded from a bundle.</exception>
        /// <exception cref="MissingComponentException">Thrown if the LootingLevelObject component is missing from a prefab.</exception>
        /// <exception cref="Exception">Thrown if a property is missing from ExcelDataManager.</exception>
        public static int[] Build()
        {
            HashSet<int> masterIds = [];
            foreach (ItemDescriptor itemDescriptor in items.OrderBy(item => item.LootingObjectId))
            {
                int masterId = GetNewItemMasterId();
                itemDescriptor.MasterId = masterId;

                Texture2D icon = assets[itemDescriptor.IconSpriteAssetId].LoadAsset<Texture2D>(itemDescriptor.IconSpriteAssetId) ?? throw new KeyNotFoundException("Could not load icon from bundle");
                Sprite iconSprite = Sprite.Create(icon, new Rect(0, 0, icon.width, icon.height), new Vector2(0.5f, 0.5f));

                MMSpriteTable.Row iconRow = new()
                {
                    id = $"icon_miscellnary_custom_{masterId}",
                    sprite = iconSprite,
                };

                List<MMSpriteTable.Row> iconSpriteTableRows = [.. ReflectionTools.GetFieldOrProperty<MMSpriteTable.Row[]>(iconSpriteTable, "rows")];
                iconSpriteTableRows.RemoveAll(row => row != null && row.id == iconRow.id);
                iconSpriteTableRows.Add(iconRow);
                ReflectionTools.SetFieldOrProperty(iconSpriteTable, "rows", iconSpriteTableRows.ToArray());

                GameObject prefab = assets[itemDescriptor.PrefabAssetName].LoadAsset<GameObject>(itemDescriptor.PrefabAssetName) ?? throw new KeyNotFoundException("Could not load prefab from bundle.");
                LootingLevelObject lootingLevelObject = prefab.GetComponent<LootingLevelObject>() ?? throw new MissingComponentException("Could not find LootingLevelObject component in prefab.");
                lootingLevelObject.itemMasterID = masterId;
                AssetTools.FixPrefabShaders(prefab);
                AssetTools.FixMeshSlicers(lootingObjectTable, prefab);

                MMLootingObjectTable.Row customRow = new()
                {
                    id = itemDescriptor.LootingObjectId,
                    prefab = prefab,
                    iconSpriteId = iconRow.id,
                    posterIconSpriteId = itemDescriptor.PosterIconSpriteId
                };

                lootingObjectTable.rows.RemoveAll(row => row != null && row.id == itemDescriptor.LootingObjectId);
                lootingObjectTable.rows.Add(customRow);
                lootingObjectTable.ClearSkinnedItemInfos();

                LocalizationData_MasterData itemNameLocalizationData = itemDescriptor.GetLocalizationItemName();
                LocalizationData_MasterData vendingMachineTooltipLocalizationData = itemDescriptor.GetLocalizationVendingMachineTooltip();
                ImmutableDictionary<string, LocalizationData_MasterData> localizationUpdated = dataManager.ExcelDataManager.LocalizationDict
                    .Remove(itemNameLocalizationData.key)
                    .Add(
                        itemNameLocalizationData.key,
                        itemNameLocalizationData
                    );
                if (itemDescriptor.DefaultVendingMachineTooltip.Length > 0)
                {
                    localizationUpdated = localizationUpdated
                        .Remove(vendingMachineTooltipLocalizationData.key)
                        .Add(
                            vendingMachineTooltipLocalizationData.key,
                            vendingMachineTooltipLocalizationData
                        );
                }
                PropertyInfo localizationProp = typeof(ExcelDataManager).GetProperty(
                    "LocalizationDict",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                ) ?? throw new Exception("Could not find ExcelDataManager.LocalizationDict property.");
                localizationProp.SetValue(dataManager.ExcelDataManager, localizationUpdated);

                ItemMasterInfo itemInfo = itemDescriptor.GetItemInfo();

                ImmutableDictionary<int, ItemMasterInfo> updated =
                    dataManager.ExcelDataManager.ItemInfoDict.Remove(masterId).Add(masterId, itemInfo);

                PropertyInfo prop = typeof(ExcelDataManager).GetProperty(
                    "ItemInfoDict",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                ) ?? throw new Exception("Could not find ExcelDataManager.ItemInfoDict property.");
                prop.SetValue(dataManager.ExcelDataManager, updated);

                if (dataManager.ExcelDataManager.GetItemInfo(masterId) == null)
                    throw new Exception("Injected item could not be read back from ExcelDataManager.");

                masterIds.Add(masterId);

                foreach (int mapId in dataManager.ExcelDataManager.SpawnableItemDict.Keys)
                {
                    SpawnableItemInfo spawnableItemDict = dataManager.ExcelDataManager.SpawnableItemDict[mapId];
                    int spawnRate = itemDescriptor.GetMapSpawnRate(mapId);
                    spawnableItemDict.MiscRateDict = spawnableItemDict.MiscRateDict.Add(masterId, spawnRate);
                }
            }
            return [.. masterIds];
        }
    }
}
