using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Observatory.Framework.Files.ParameterTypes;

namespace Observatory.Framework.Files.Journal
{
    public class CarrierJump : JournalBase
    {
        public string StarSystem { get; init; }
        public ulong SystemAddress { get; init; }

        [JsonConverter(typeof(Converters.StarPosConverter))]
        public StarPosition StarPos { get; init; }
        public string Body { get; init; }
        public int BodyID { get; init; }
        public string BodyType { get; init; }

        [JsonConverter(typeof(Converters.LegacyFactionConverter<SystemFaction>))]
        public SystemFaction SystemFaction { get; init; }

        [Obsolete(JournalUtilities.ObsoleteMessage)]
        public string FactionState
        {
            get { return SystemFaction?.FactionState; }
            init
            {
                //Stale Data, discard
            }
        }
        public string SystemAllegiance { get; init; }
        public string SystemEconomy { get; init; }
        public string SystemEconomy_Localised { get; init; }
        public string SystemSecondEconomy { get; init; }
        public string SystemSecondEconomy_Localised { get; init; }
        public string SystemGovernment { get; init; }
        public string SystemGovernment_Localised { get; init; }
        public string SystemSecurity { get; init; }
        public string SystemSecurity_Localised { get; init; }
        public long Population { get; init; }
        public bool Wanted { get; init; }
        public ImmutableList<SystemFaction> Factions { get; init; }
        public ImmutableList<Conflict> Conflicts { get; init; }
        public ImmutableList<string> Powers { get; init; }
        public string PowerplayState { get; init; }
        public double PowerplayStateControlProgress { get; init; }
        public int PowerplayStateReinforcement { get; init; }
        public int PowerplayStateUndermining { get; init; }
        public ImmutableList<PowerplayStateConflictProgress> PowerplayConflictProgress { get; init; }
        public bool Taxi { get; init; }
        public bool Multicrew { get; init; }
        public ThargoidWar ThargoidWar { get; init; }
        public string ControllingPower { get; init; }
        public bool Docked { get; init; }
        public bool OnFoot { get; init; }

        /// <summary>
        /// Name of the station at which this event occurred.
        /// </summary>
        public string StationName { get; init; }
        public string StationType { get; init; }
        public ulong MarketID { get; init; }
        public Faction StationFaction { get; init; }
        public string StationGovernment { get; init; }
        public string StationGovernment_Localised { get; init; }
        public StationService StationServices { get; init; }
        public string StationEconomy { get; init; }
        public string StationEconomy_Localised { get; init; }
        public ImmutableList<StationEconomy> StationEconomies { get; init; }
    }
}
