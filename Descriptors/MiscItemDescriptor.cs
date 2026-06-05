using Bifrost.Cooked;
using Bifrost.ItemMiscellany;
using ItemsAPI.Enums;

namespace ItemsAPI.Descriptors
{
    /// <summary>
    /// A custom misc item descriptor
    /// </summary>
    public class MiscItemDescriptor(string lootingObjectId, string prefabAssetName, string defaultItemName)
        : ItemDescriptor(lootingObjectId, prefabAssetName, defaultItemName)
    {
        /// <summary>
        /// Whether it hides the camera when holding the item.
        /// </summary>
        public bool IsHidingCamera { get; set; } = false;

        /// <summary>
        /// Whether the item can be exchanged with heal bottle on vending machines.
        /// </summary>
        public new bool IsExchangeableOnVendingMachine { get; set; } = true;
        /// <summary>
        /// Spawn rate of the item. The lower the value is the rarest the item will appear.
        /// </summary>
        /// <remarks>
        /// Used only if there's no spawn rate defined by map.
        /// The impact of the value mostly depends of the other items (including vanilla) spawn rates.
        /// The chance of an item to spawn is also drived by its KeyGroup and the total quantity of
        /// items to spawn is limited by its mean price.
        /// </remarks>
        public new int DefaultSpawnRate { get; set; } = 105;

        /// <summary>
        /// Create an ItemMasterInfo object for the current item.
        /// </summary>
        /// <returns>The ItemMasterInfo object</returns>
        public override ItemMasterInfo GetItemInfo()
        {
            ItemMiscellany_MasterData data = new()
            {
                id = MasterId,
                looting_object_id = LootingObjectId,
                vending_machine_tooltip_string = DefaultVendingMachineTooltip.Length > 0 ? $"STRING_VENDING_MACHINE_TOOLTIP_{MasterId}" : "",
                name = $"STRING_ITEM_NAME_{MasterId}",
                tool_tip_string = [$"STRING_ITEM_NAME_{MasterId}"],

                price_for_sell_min = MinPrice,
                price_for_sell_max = MaxPrice,
                weight = Weight,

                item_drop_id = 0,
                attach_socket_name = AttachSocketName,
                puppet_handheld_state = (int)PuppetHandheldState,

                use_vending_machine_exchange = IsExchangeableOnVendingMachine,
                is_preserved_on_wipe = IsPreservedOnWipe,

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

                sound_aggro_per_use = 0,
                sound_aggro_in_hand_per_tick = 0,
                sound_aggro_in_hand_toggle_on_per_tick = 0,
                hide_item_by_emote = IsHideWhenEmote,
                is_promotion_item = false,
                is_promotion_item_hidden = false,

                accessory_group = 0,
                is_hide_my_camera = IsHidingCamera,
                forbid_change = ForbidChange,
                key_group = KeyGroup.ToGameString(),
                scrap_animation_state_name = string.Empty,
                is_moving_scrap_animation = false,
                scrap_animation_loop = false,
                use_bonus_item = PosterIconSpriteId.Length > 0,

            };
            return new ItemMiscellanyInfo(data);
        }
    }
}
