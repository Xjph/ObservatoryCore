using System.Collections.Immutable;
using Observatory.Framework.Files.ParameterTypes;

namespace Observatory.Framework.Files
{
    /// <summary>
    /// Elite Dangerous fcmaterials.json file. Contains data about current fleet carrier bartender stock.
    /// </summary>
    public class FCMaterialsFile : Journal.JournalBase
    {
        /// <summary>
        /// ID of the market at this carrier.
        /// </summary>
        public ulong MarketID { get; init; }

        /// <summary>
        /// Player facing ID of the carrier.
        /// </summary>
        public string CarrierID { get; init; }

        /// <summary>
        /// Name of the carrier.
        /// </summary>
        public string CarrierName { get; init; }

        /// <summary>
        /// List of items in stock and in demand from the carrier bartender.
        /// </summary>
        public ImmutableList<FCMaterial> Items { get; init; }
    }
}
