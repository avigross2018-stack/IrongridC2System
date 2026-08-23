using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IronGridProducer.Models
{
    public class AssetLive
    {
        public int AssetId { get; set; }
        public string AssetType { get; set; } = string.Empty;
        public string RawValue { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}