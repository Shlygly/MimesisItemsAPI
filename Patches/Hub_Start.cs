using HarmonyLib;
using ItemsAPI.Builders;

namespace ItemsAPI.Patches
{
    [HarmonyPatch(typeof(Hub), "Start")]
    internal static class Hub_Start
    {
        private static void Postfix()
        {
            try
            {
                ItemsAPI.Log("Initializing loot item builder...");
                LootItemBuilder.Initialize();
                int registeredItemsCount = LootItemBuilder.Items.Length;
                ItemsAPI.Log($"Adding {registeredItemsCount} item(s)...");
                int builtItemsCount = LootItemBuilder.BuildAllItems().Length;
                ItemsAPI.Log($"{builtItemsCount} of {registeredItemsCount} loot item(s) added to the game !");
            }
            catch (Exception e)
            {
                ItemsAPI.Log(e);
            }
        }
    }
}