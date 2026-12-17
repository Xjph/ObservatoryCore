namespace Observatory.Framework.Files.Journal
{
    public class SellWeapon : JournalBase
    {
        public string Name { get; init; }
        public string Name_Localised { get; init; }
        public int Price { get; init; }
        public ulong SuitModuleID { get; init; }
    }
}
