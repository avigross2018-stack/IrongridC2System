using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AssetsApi.DTOs
{
    public class UpdateAssetDto
    {
        public int Id { get; set; }
        public int UnitId { get; set; }
        [Required]
        public string AssetSerial { get; set; } = string.Empty;
        public string AssetType { get; set; } = "GenericAsset";       
    }
}