using Org.Ethasia.Fundetected.Interactors.Items;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class ItemMasterDataProvider : IItemMasterDataProvider
    {
        private WeaponMasterDataProvider weapons = new WeaponMasterDataProvider();
        private ArmorMasterDataProvider armors = new ArmorMasterDataProvider();
        private JewelryMasterDataProvider jewelry = new JewelryMasterDataProvider();
        private PotionMasterDataProvider potions = new PotionMasterDataProvider();

        public ItemMasterData FindMasterDataByUniqueId(string uniqueId)
        {
            if (string.IsNullOrEmpty(uniqueId))
            {
                return null;
            }

            ItemMasterData result = weapons.GetMasterDataByUniqueId(uniqueId);

            if (result == null)
            {
                result = armors.GetMasterDataByUniqueId(uniqueId);
            }

            if (result == null)
            {
                result = jewelry.GetMasterDataByUniqueId(uniqueId);
            }

            if (result == null)
            {
                result = potions.GetMasterDataByUniqueId(uniqueId);
            }

            return result;
        }
    }
}