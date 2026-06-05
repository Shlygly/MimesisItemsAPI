using Bifrost.ConstEnum;
using Bifrost.Cooked;
using Bifrost.ItemConsumable;

namespace ItemsAPI.Descriptors
{
    /// <summary>
    /// A custom consumable item descriptor
    /// </summary>
    public class ConsumableItemDescriptor(string lootingObjectId, string prefabAssetName, string defaultItemName)
        : ItemDescriptor(lootingObjectId, prefabAssetName, defaultItemName)
    {
        /// <summary>
        /// The type of consumable.
        /// </summary>
        public ConsumeItemType ConsumeType { get; set; } = ConsumeItemType.Bullet;
        /// <summary>
        /// The type of bullet (in case of Bullet ConsumeType).
        /// </summary>
        public BulletType BulletType { get; set; } = BulletType.Invalid;
        /// <summary>
        /// The count of items that can be stack in one inventory slot (unused yet).
        /// </summary>
        public int MaxStackCount { get; set; } = 1;
        /// <summary>
        /// The number of times one item can be consumed.
        /// </summary>
        public int DefaultProvideCount { get; set; } = 1;
        /// <summary>
        /// The ID of the effect to apply to the player when he consume the item (only if ConsumeType is Potion).
        /// </summary>
        public int UseEffectId { get; set; } = 0;

        /// <summary>
        /// Create an ItemMasterInfo object for the current item.
        /// </summary>
        /// <returns>The ItemMasterInfo object</returns>
        public override ItemMasterInfo GetItemInfo()
        {
            ItemConsumable_MasterData data = new()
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

                consume_type = (int)ConsumeType,
                bullet_type = (int)BulletType,
                max_stack_count = MaxStackCount,
                default_provide_count = DefaultProvideCount,
                link_skill_target_effect_data_id = UseEffectId
            };
            return new ItemConsumableInfo(data);
        }
    }
}
