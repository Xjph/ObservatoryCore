using System.Text.Json.Serialization;

namespace Observatory.Framework.Files.ParameterTypes
{
    public class CarrierFinanceType
    {
        public long CarrierBalance { get; init; }
        public long ReserveBalance { get; init; }
        public long AvailableBalance { get; init; }
        public int ReservePercent { get; init; }

        [Obsolete("Removed from newer journals in favour of per-service tax rates.")]
        public int TaxRate { get; init; }

        [JsonPropertyName("TaxRate_outfitting")]
        public int TaxRateOutfitting { get; init; }

        [JsonPropertyName("TaxRate_pioneersupplies")]
        public int TaxRatePioneer { get; init; }

        [JsonPropertyName("TaxRate_rearm")]
        public int TaxRateRearm { get; init; }

        [JsonPropertyName("TaxRate_refuel")]
        public int TaxRateRefuel { get; init; }

        [JsonPropertyName("TaxRate_repair")]
        public int TaxRateRepair { get; init; }

        [JsonPropertyName("TaxRate_shipyard")]
        public int TaxRateShipyard { get; init; }
    }
}
