namespace Observatory.Framework.Files.Journal
{
    public class MissionFailed : JournalBase
    {
        public string Name { get; init; }
        public string Name_Localised { get; init; }
        public string LocalisedName
        {
            get => Name_Localised;
            init { Name_Localised = value; }
        }
        public ulong MissionID { get; init; }
        public long Fine { get; init; }
    }
}
