using System;
using System.Collections.Generic;
using System.Text;

namespace Observatory.Framework.Files.ParameterTypes
{
    public class Jurisdiction
    {
        public string Type { get; init; }
        public string Name { get; init; }
        public ulong FactionID { get; init; }
        public int CrimeTier { get; init; }
        public int Bounty { get; init; }
        public int Fine { get; init; }
    }
}
