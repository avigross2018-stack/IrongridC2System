using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetsApi.DTOs
{
    public class AssetByIdDto
    {
        public int Id { get; set; }
        public int UnitId { get; set; }
        public string AssetSerial { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;      
    }
}