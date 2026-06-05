using UnityEngine;

namespace ItemsAPI.Descriptors
{
    /// <summary>
    /// A custom vending machine descriptor
    /// </summary>
    public class VendingMachineDescriptor
    {
        /// <summary>
        /// Instantiate a new vending machine.
        /// </summary>
        /// <param name="itemMasterID">The existing itemMasterID.</param>
        /// <param name="price">The buying price.</param>
        /// <param name="position">The position of the machine in the maintenance scene.</param>
        /// <param name="rotation">The rotation of the machine.</param>
        public VendingMachineDescriptor(int itemMasterID, int price, Vector3 position, Quaternion? rotation = null)
        {
            this.itemMasterID = itemMasterID;
            Price = price;
            Position = position;
            Rotation = rotation ?? new Quaternion(0, 1, 0, 0);
        }

        /// <summary>
        /// Instantiate a new vending machine.
        /// </summary>
        /// <param name="item">A custom item descriptor.</param>
        /// <param name="price">The buying price.</param>
        /// <param name="position">The position of the machine in the maintenance scene.</param>
        /// <param name="rotation">The rotation of the machine.</param>
        public VendingMachineDescriptor(ItemDescriptor item, int price, Vector3 position, Quaternion? rotation = null)
        {
            this.item = item;
            Price = price;
            Position = position;
            Rotation = rotation ?? new Quaternion(0, 1, 0, 0);
        }

        private int itemMasterID = 0;
        private ItemDescriptor item = null;

        /// <summary>
        /// Buying price.
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// The position of the machine in the maintenance scene.
        /// </summary>
        public Vector3 Position { get; set; }
        /// <summary>
        /// The rotation of the machine in the maintenance scene.
        /// </summary>
        public Quaternion Rotation { get; set; } = new Quaternion(0, 1, 0, 0);

        /// <summary>
        /// The item icon height in the machine.
        /// </summary>
        public float ItemYOffset { get; set; } = 0f;
        /// <summary>
        /// The item icon angle.
        /// </summary>
        public float ItemXRotation { get; set; } = 60f;
        /// <summary>
        /// The item icon size.
        /// </summary>
        public float ItemScale { get; set; } = 1.0f;

        /// <summary>
        /// The item icon rotation speed.
        /// </summary>
        public float ItemAnimationRotSpeed { get; set; } = 15f;
        /// <summary>
        /// The item icon oscillation frequency.
        /// </summary>
        public float ItemAnimationOscFreq { get; set; } = 1f;
        /// <summary>
        /// The item icon oscillation amplitude.
        /// </summary>
        public float ItemAnimationOscAmp { get; set; } = 0.1f;

        /// <summary>
        /// Get the sold item's master ID.
        /// </summary>
        /// <returns>The item master ID.</returns>
        /// <exception cref="NullReferenceException">Thrown if there is no itemMasterID or itemDescriptor.</exception>
        public int GetItemMasterID()
        {
            if (itemMasterID > 0)
                return itemMasterID;
            else if (item != null && item.MasterId > 0)
                return item.MasterId;
            else
                throw new NullReferenceException("Missing vending machine Item or MasterID");
        }

        /// <summary>
        /// Set the sold item by its ID.
        /// </summary>
        /// <param name="itemMasterID">The item master ID.</param>
        public void SetItem(int itemMasterID)
        {
            this.itemMasterID = itemMasterID;
            item = null;
        }

        /// <summary>
        /// Set the sold item by its ItemDescriptor.
        /// </summary>
        /// <param name="item">The ItemDescriptor.</param>
        /// <exception cref="ArgumentException">Thrown if the ItemDescriptor is not a consumable.</exception>
        public void SetItem(ItemDescriptor item)
        {
            if (item is not ConsumableItemDescriptor)
                throw new ArgumentException("Only Consumable items can be used in vending machine.");

            itemMasterID = 0;
            this.item = item;
        }
    }
}
