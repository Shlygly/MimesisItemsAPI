using System.Reflection;
using Bifrost.ConstEnum;
using Bifrost.ItemMiscellany;
using Bifrost.LocalizationData;
using ItemsAPI.Enums;
using ItemsAPI.Helpers;

namespace ItemsAPI.Descriptors
{
    /// <summary>
    /// A custom loot item descriptor
    /// </summary>
    public class LootItemDescriptor(string lootingObjectId, string prefabAssetName, string defaultItemName)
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
        public bool IsExchangeableOnVendingMachine { get; set; } = true;
        /// <summary>
        /// Whether the items in the tram are preserved when everybody dies on a map.
        /// </summary>
        public bool IsPreservedOnWipe { get; set; } = false;
        /// <summary>
        /// Whether it hides the camera when holding the item.
        /// </summary>
        public bool IsHidingCamera { get; set; } = false;

        /// <summary>
        /// Spawn rate of the item. The lower the value is the rarest the item will appear.
        /// </summary>
        /// <remarks>
        /// Used only if there's no spawn rate defined by map.
        /// The impact of the value mostly depends of the other items (including vanilla) spawn rates.
        /// The chance of an item to spawn is also drived by its KeyGroup and the total quantity of
        /// items to spawn is limited by its mean price.
        /// </remarks>
        public int DefaultSpawnRate { get; set; } = 105;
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
        public LootItemDescriptor AddLocalizedItemName(string lang, string name)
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
        public LootItemDescriptor AddLocalizedItemName(IDictionary<string, string> names)
        {
            foreach (KeyValuePair<string, string> langName in names)
                AddLocalizedItemName(langName.Key, langName.Value);
            return this;
        }
        /// <summary>
        /// Create a LocalizationData object for the current item.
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
        /// Defines the spawn rate for a specific map ID.
        /// </summary>
        /// <param name="mapId">The map ID.</param>
        /// <param name="spawnRate">The spawn rate.</param>
        /// <returns>The current instance.</returns>
        public LootItemDescriptor SetMapSpawnRate(int mapId, int spawnRate)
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
        /// Create an ItemMiscellany object for the current item.
        /// </summary>
        /// <returns>The ItemMiscellany_MasterData object</returns>
        public ItemMiscellany_MasterData GetItemMiscellany()
        {
            return new ItemMiscellany_MasterData()
            {
                id = MasterId,
                name = $"STRING_ITEM_NAME_{MasterId}",
                tool_tip_string = [$"STRING_ITEM_NAME_{MasterId}"],
                looting_object_id = LootingObjectId,

                price_for_sell_min = MinPrice,
                price_for_sell_max = MaxPrice,
                weight = Weight,

                key_group = KeyGroup.ToGameString(),
                item_drop_id = 0,
                attach_socket_name = AttachSocketName,
                puppet_handheld_state = (int)PuppetHandheldState,

                forbid_change = ForbidChange,
                use_vending_machine_exchange = IsExchangeableOnVendingMachine,
                is_preserved_on_wipe = IsPreservedOnWipe,

                accessory_group = 0,
                is_hide_my_camera = IsHidingCamera,

                handheld_auraskill_id = 0,
                handheld_abnormal_id = 0,

                spawn_fieldskill_id = 0,
                spawn_fieldskill_env_condition = 0,
                spawn_fieldskill_enclosure_condition = 0,
                spawn_fieldskill_time_min = 0,
                spawn_fieldskill_time_max = 0,
                spawn_fieldskill_wait_time = 0,
                fieldskill_spawn_rate = 0,
                spawn_fieldskill_wait_effect = [],

                scrap_animation_state_name = string.Empty,
                is_moving_scrap_animation = false,
                scrap_animation_loop = false,

                use_bonus_item = PosterIconSpriteId.Length > 0,
                sound_aggro_per_use = 0,
                sound_aggro_in_hand_per_tick = 0,
                sound_aggro_in_hand_toggle_on_per_tick = 0,
                hide_item_by_emote = IsHideWhenEmote,
                is_promotion_item = false,
                is_promotion_item_hidden = false,
            };
        }
    }
}
