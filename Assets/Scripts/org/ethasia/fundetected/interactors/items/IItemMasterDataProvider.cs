namespace Org.Ethasia.Fundetected.Interactors.Items
{
    public interface IItemMasterDataProvider
    {
        ItemMasterData FindMasterDataByUniqueId(string uniqueId);
    }
}