using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetsApi.DTOs
{
    public class CriticalAsstetsDto
    {
        public int AssetId { get; set; }
        public string AssetType { get; set; } = string.Empty;
        public string ProcessedStatus { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public DateTime LastUpdate { get; set; }
        public string AssetSerial { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
    }
}