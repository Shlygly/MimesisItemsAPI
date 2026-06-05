using System.Reflection;
using Bifrost.ConstEnum;
using Bifrost.Cooked;
using Bifrost.LocalizationData;
using ItemsAPI.Enums;
using ItemsAPI.Helpers;

namespace ItemsAPI.Descriptors
{
    /// <summary>
    /// A custom item descriptor.
    /// </summary>
    public abstract class ItemDescriptor(string lootingObjectId, string prefabAssetName, string defaultItemName)
    {
        /// <summary>
        /// Unique item ID (automatically set on runtime).
        /// </summary>
        public int MasterId { get; set; }
        /// <summary>
        /// Unique looting object ID for looting table declaration.
        /// </summary>
        public string LootingObjectId { get; set; } = lootingObjectId;

        /// <summary>
        /// Prefab asset name used in asset bundle.
        /// </summary>
        public string PrefabAssetName { get; set; } = prefabAssetName;
        /// <summary>
        /// Icon asset name used in asset bundle.
        /// </summary>
        public string IconSpriteAssetId { get; set; } = string.Empty;
        /// <summary>
        /// Poster icon asset name used in asset bundle.
        /// </summary>
        public string PosterIconSpriteId { get; set; } = string.Empty;

        /// <summary>
        /// Item name as it will appear in game.
        /// </summary>
        /// <remarks>
        /// Used only if there's no localized name for the current language.
        /// </remarks>
        public string DefaultItemName { get; set; } = defaultItemName;
        /// <summary>
        /// Item localized names by language.
        /// </summary>
        public Dictionary<string, string> LocalizedItemNames { get; } = [];
        /// <summary>
        /// Tooltip as it will appear when pointing at a vending machine.
        /// </summary>
        /// <remarks>
        /// Used only if there's no localized vending machine tooltip for the current language.
        /// </remarks>
        public string DefaultVendingMachineTooltip { get; set; } = "";
        /// <summary>
        /// Vending machine tooltip by language.
        /// </summary>
        public Dictionary<string, string> LocalizedVendingMachineTooltip { get; } = [];

        /// <summary>
        /// Minimum sell price.
        /// </summary>
        public int MinPrice { get; set; } = 5;
        /// <summary>
        /// Maximum sell price.
        /// </summary>
        public int MaxPrice { get; set; } = 10;
        /// <summary>
        /// Item's weight (in grams).
        /// </summary>
        public int Weight { get; set; } = 4;
        /// <summary>
        /// Defines where the item is allow to spawn.
        /// </summary>
        public KeyGroup KeyGroup { get; set; } = KeyGroup.None;
        /// <summary>
        /// Name of the gameobject used to attach the item to the MimicPuppet actor (must have a SocketNodeMarker component).
        /// </summary>
        /// <remarks>
        /// The game will search for SocketNodeMarker with the same name inside the MimicPuppet actor, instanciate the item
        /// as a child of the gameobject and copy the item's SocketNodeMarker transform to its root transform.
        /// </remarks>
        /// <example>
        /// holdWeaponSocket,
        /// holdMeleeSocket,
        /// holdFlashlightSocket,
        /// Weapon_guitar,
        /// twoHandCarryCargoSocket,
        /// socket_scrap_boxcar,
        /// necklaceSocket,
        /// petalhatSocket,
        /// holdGatSocket,
        /// holdfrogheadgearSocket,
        /// holdchickenheadgearSocket,
        /// holdpumpkinheadgearSocket,
        /// holdCapSocket,
        /// holdGlassSocket
        /// </example>
        public string AttachSocketName { get; set; } = string.Empty;
        /// <summary>
        /// The way actors will hold the item.
        /// </summary>
        public PuppetHandheldState PuppetHandheldState { get; set; } = PuppetHandheldState.Empty;
        /// <summary>
        /// Whether the item is hidden during an emote.
        /// </summary>
        public bool IsHideWhenEmote { get; set; } = false;
        /// <summary>
        /// Whether the player can't change the selected inventory slot when he hold this item.
        /// </summary>
        public bool ForbidChange { get; set; } = false;
        /// <summary>
        /// Whether the item can be exchanged with heal bottle on vending machines.
        /// </summary>
        public bool IsExchangeableOnVendingMachine { get; set; } = false;
        /// <summary>
        /// Whether the items in the tram are preserved when everybody dies on a map.
        /// </summary>
        public bool IsPreservedOnWipe { get; set; } = false;

        /// <summary>
        /// Spawn rate of the item. The lower the value is the rarest the item will appear.
        /// </summary>
        /// <remarks>
        /// Used only if there's no spawn rate defined by map.
        /// The impact of the value mostly depends of the other items (including vanilla) spawn rates.
        /// The chance of an item to spawn is also drived by its KeyGroup and the total quantity of
        /// items to spawn is limited by its mean price.
        /// </remarks>
        public int DefaultSpawnRate { get; set; } = 0;
        /// <summary>
        /// Spawn rate by map ID.
        /// </summary>
        public Dictionary<int, int> SpawnRateByMap { get; set; } = new Dictionary<int, int> { { 999, 0 } };

        /// <summary>
        /// Defines the item's name for a specific language.
        /// </summary>
        /// <param name="lang">The lang identifier.</param>
        /// <param name="name">The name of the item.</param>
        /// <returns>The current instance.</returns>
        /// <exception cref="ArgumentException">Thrown if the lang parameter is not recognized by the game.</exception>
        public ItemDescriptor AddLocalizedItemName(string lang, string name)
        {
            if (!LocalizationTools.GetAvailableLocalizationKeys().Contains(lang))
                throw new ArgumentException($"Invalid lang key : \"{lang}\" is not accepted by the game.");
            LocalizedItemNames.Add(lang, name);
            return this;
        }
        /// <summary>
        /// Defines the item's name for multiple languages at the same time.
        /// </summary>
        /// <param name="names">A lang/name dictionnary.</param>
        /// <returns>The current instance.</returns>
        /// <exception cref="ArgumentException">Thrown if any lang parameter is not recognized by the game.</exception>
        public ItemDescriptor AddLocalizedItemName(IDictionary<string, string> names)
        {
            foreach (KeyValuePair<string, string> langName in names)
                AddLocalizedItemName(langName.Key, langName.Value);
            return this;
        }
        /// <summary>
        /// Create a LocalizationData object for the current item's name.
        /// </summary>
        /// <returns>The LocalizationData_MasterData object</returns>
        public LocalizationData_MasterData GetLocalizationItemName()
        {
            LocalizationData_MasterData data = new() { key = $"STRING_ITEM_NAME_{MasterId}" };
            foreach (string lang in LocalizationTools.GetAvailableLocalizationKeys())
            {
                FieldInfo field = data.GetType().GetField(lang);
                if (LocalizedItemNames.ContainsKey(lang))
                    field.SetValue(data, LocalizedItemNames[lang]);
                else
                    field.SetValue(data, DefaultItemName);
            }
            return data;
        }
        /// <summary>
        /// Defines the vending machine tooltip for a specific language.
        /// </summary>
        /// <param name="lang">The lang identifier.</param>
        /// <param name="tooltip">The vending machine tooltip.</param>
        /// <returns>The current instance.</returns>
        /// <exception cref="ArgumentException">Thrown if the lang parameter is not recognized by the game.</exception>
        public ItemDescriptor AddLocalizedVendingMachineTooltip(string lang, string tooltip)
        {
            if (!LocalizationTools.GetAvailableLocalizationKeys().Contains(lang))
                throw new ArgumentException($"Invalid lang key : \"{lang}\" is not accepted by the game.");
            LocalizedVendingMachineTooltip.Add(lang, tooltip);
            return this;
        }
        /// <summary>
        /// Defines the item's vending machine tooltip for multiple languages at the same time.
        /// </summary>
        /// <param name="tooltips">A lang/tooltip dictionnary.</param>
        /// <returns>The current instance.</returns>
        /// <exception cref="ArgumentException">Thrown if any lang parameter is not recognized by the game.</exception>
        public ItemDescriptor AddLocalizedVendingMachineTooltip(IDictionary<string, string> tooltips)
        {
            foreach (KeyValuePair<string, string> langTooltip in tooltips)
                AddLocalizedVendingMachineTooltip(langTooltip.Key, langTooltip.Value);
            return this;
        }
        /// <summary>
        /// Create a LocalizationData object for the current item's vending machine tooltip.
        /// </summary>
        /// <returns>The LocalizationData_MasterData object</returns>
        public LocalizationData_MasterData GetLocalizationVendingMachineTooltip()
        {
            LocalizationData_MasterData data = new() { key = $"STRING_VENDING_MACHINE_TOOLTIP_{MasterId}" };
            foreach (string lang in LocalizationTools.GetAvailableLocalizationKeys())
            {
                FieldInfo field = data.GetType().GetField(lang);
                if (LocalizedVendingMachineTooltip.ContainsKey(lang))
                    field.SetValue(data, LocalizedVendingMachineTooltip[lang]);
                else
                    field.SetValue(data, DefaultVendingMachineTooltip);
            }
            return data;
        }

        /// <summary>
        /// Defines the spawn rate for a specific map ID.
        /// </summary>
        /// <param name="mapId">The map ID.</param>
        /// <param name="spawnRate">The spawn rate.</param>
        /// <returns>The current instance.</returns>
        public ItemDescriptor SetMapSpawnRate(int mapId, int spawnRate)
        {
            if (SpawnRateByMap.ContainsKey(mapId))
                SpawnRateByMap[mapId] = spawnRate;
            else
                SpawnRateByMap.Add(mapId, spawnRate);
            return this;
        }

        /// <summary>
        /// Retrieves the spawn rate for a specific map (even if it hasn't been cleary defined).
        /// </summary>
        /// <param name="mapId">The map ID.</param>
        /// <returns>Spawn rate</returns>
        public int GetMapSpawnRate(int mapId)
        {
            return SpawnRateByMap.TryGetValue(mapId, out int mapSpawnRate) ? mapSpawnRate : DefaultSpawnRate;
        }

        /// <summary>
        /// Create an ItemMasterInfo object for the current item.
        /// </summary>
        /// <returns>The ItemMasterInfo object</returns>
        public abstract ItemMasterInfo GetItemInfo();
    }
}
