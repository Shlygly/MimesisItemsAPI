using HarmonyLib;
using ItemsAPI.Builders;

namespace ItemsAPI.Pachtes
{
    [HarmonyPatch(typeof(ExcelDataManager), "GetShopGroupPriceList", [typeof(int)])]
    internal static class ExcelDataManager_GetShopGroupPriceList
    {
        private static void Postfix(ref List<(int masterid, int price)> __result)
        {
            try
            {
                VendingMachineBuilder.BuildShopPrices(__result);
            }
            catch (Exception e)
            {
                ItemsAPI.Log(e);
            }
        }
    }
}

