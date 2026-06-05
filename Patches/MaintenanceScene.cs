using HarmonyLib;
using ItemsAPI.Builders;

namespace ItemsAPI.Pachtes
{
    [HarmonyPatch(typeof(MaintenanceScene), "Start")]
    internal static class MaintenanceScene_Start
    {
        private static void Prefix(MaintenanceScene __instance)
        {
            try
            {
                int registeredVendingMachinesCount = VendingMachineBuilder.VendingMachines.Length;
                ItemsAPI.Log($"Adding {registeredVendingMachinesCount} vending machine(s)...");
                int builtVendingMachinesCount = VendingMachineBuilder.BuildMaintenanceScene(__instance).Length;
                ItemsAPI.Log($"{builtVendingMachinesCount} of {registeredVendingMachinesCount} vending machine(s) added to the game !");
            }
            catch (Exception e)
            {
                ItemsAPI.Log(e);
            }
        }
    }
}
