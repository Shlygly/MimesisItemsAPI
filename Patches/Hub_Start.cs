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
                ItemsAPI.Log("Initializing item builder...");
                ItemBuilder.Initialize();
                int registeredItemsCount = ItemBuilder.Items.Length;
                ItemsAPI.Log($"Adding {registeredItemsCount} item(s)...");
                int builtItemsCount = ItemBuilder.Build().Length;
                ItemsAPI.Log($"{builtItemsCount} of {registeredItemsCount} item(s) added to the game !");
            }
            catch (Exception e)
            {
                ItemsAPI.Log(e);
            }
        }
    }
}