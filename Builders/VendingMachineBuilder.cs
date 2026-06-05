using HarmonyLib;
using ItemsAPI.Descriptors;
using ItemsAPI.Helpers;
using UnityEngine;

namespace ItemsAPI.Builders
{
    /// <summary>
    /// Builder for vending machines.
    /// </summary>
    public static class VendingMachineBuilder
    {
        private static readonly List<VendingMachineDescriptor> vendingMachines = [];

        /// <summary>
        /// List of registered vending machines
        /// </summary>
        public static VendingMachineDescriptor[] VendingMachines { get { return [.. vendingMachines]; } }

        /// <summary>
        /// Register a vending machine to be build.
        /// </summary>
        /// <param name="vendingMachineDescriptor">The vending machine descriptor.</param>
        /// <returns>The registered vending machine descriptor.</returns>
        public static VendingMachineDescriptor RegisterVendingMachine(VendingMachineDescriptor vendingMachineDescriptor)
        {
            vendingMachines.Add(vendingMachineDescriptor);
            return vendingMachineDescriptor;
        }

        /// <summary>
        /// Build all previously registered vending machines in the maintenance scene.
        /// </summary>
        /// <param name="scene">The maintenance scene.</param>
        /// <returns>A list of built vending machines gameobject names.</returns>
        public static string[] BuildMaintenanceScene(MaintenanceScene scene)
        {
            HashSet<string> gameObjectNames = [];
            Transform room = ReflectionTools.GetFieldOrProperty<Transform>(scene, "maintenanceRoomRoot");
            Transform vendingMachineGroup = room.transform.Find("VendingMachine");
            GameObject vendingMachineAsset = vendingMachineGroup.GetChild(0).gameObject;
            for (int i = 0; i < vendingMachines.Count; i++)
            {
                try
                {
                    VendingMachineDescriptor descriptor = vendingMachines[i];
                    int itemMasterID = descriptor.GetItemMasterID();
                    string vendingMachineName = $"Vending machine_{i}_{itemMasterID}";

                    if (vendingMachineGroup.Find(vendingMachineName) != null)
                        continue;

                    GameObject vendingMachine = GameObject.Instantiate(vendingMachineAsset, vendingMachineGroup);
                    vendingMachine.name = vendingMachineName;

                    Transform iconContainer = vendingMachine.transform.Find("FeedbackBound").Find("IconContainer");
                    HashSet<string> iconContainerChildNames = ["Icon", "ItemRoot"];
                    iconContainer
                        .Cast<Transform>()
                        .Where(child => !iconContainerChildNames.Contains(child.name))
                        .Do(child => UnityEngine.Object.Destroy(child.gameObject));

                    vendingMachine.transform.position = descriptor.Position;
                    vendingMachine.transform.rotation = descriptor.Rotation;

                    VendingMachineLevelObject levelObject = vendingMachine.GetComponent<VendingMachineLevelObject>();
                    levelObject.itemMasterID = itemMasterID;

                    Transform itemRoot = ReflectionTools.GetFieldOrProperty<Transform>(levelObject, "vendingMachineItemRoot");
                    itemRoot.localPosition += Vector3.up * descriptor.ItemYOffset;
                    itemRoot.eulerAngles = new Vector3(descriptor.ItemXRotation, 0f, 0f);
                    itemRoot.localScale = new Vector3(descriptor.ItemScale, descriptor.ItemScale, descriptor.ItemScale);

                    SimpleTransformAnimation itemAnimation = iconContainer.GetComponent<SimpleTransformAnimation>();
                    ReflectionTools.SetFieldOrProperty(itemAnimation, "rotY", descriptor.ItemAnimationRotSpeed);
                    ReflectionTools.SetFieldOrProperty(itemAnimation, "sinMoveYFreq", descriptor.ItemAnimationOscFreq);
                    ReflectionTools.SetFieldOrProperty(itemAnimation, "sinMoveYAmp", descriptor.ItemAnimationOscAmp);

                    gameObjectNames.Add(vendingMachineName);
                }
                catch (Exception ex)
                {
                    ItemsAPI.Log(ex);
                }
            }
            return [.. gameObjectNames];
        }

        /// <summary>
        /// Build all previously registered vending machines item's prices.
        /// </summary>
        /// <param name="shopPrices">The shop prices list.</param>
        /// <returns>A list of registered item IDs.</returns>
        public static int[] BuildShopPrices(List<(int masterid, int price)> shopPrices)
        {
            HashSet<int> masterIds = [];
            for (int i = 0; i < vendingMachines.Count; i++)
            {
                try
                {
                    int itemMasterID = vendingMachines[i].GetItemMasterID();
                    shopPrices.RemoveAll(item => item.masterid == itemMasterID);
                    shopPrices.Add((itemMasterID, vendingMachines[i].Price));
                    masterIds.Add(itemMasterID);
                }
                catch (Exception e)
                {
                    ItemsAPI.Log(e);
                }
            }
            return [.. masterIds];
        }
    }
}
