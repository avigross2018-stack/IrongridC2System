using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IronGridConsumer.Models
{
    public class Asset
    {
        public int Id { get; set; }
        public int UnitId { get; set; }
        public Unit Unit { get; set; } = null!;
        public string AssetSerial { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
        public AssetLive AssetLive { get; set; } = null!;
    }
}