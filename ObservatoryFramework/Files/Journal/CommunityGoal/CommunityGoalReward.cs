namespace Observatory.Framework.Files.Journal
{
    public class CommunityGoalReward : JournalBase
    {
        public ulong CGID { get; init; }
        public string Name { get; init; }
        public string System { get; init; }
        public long Reward { get; init; }
    }
}
