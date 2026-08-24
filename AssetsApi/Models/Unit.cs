using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetsApi.Models
{
    public class Unit
    {
        public int Id { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;

        public ICollection<Asset> Assets { get; set; } = new List<Asset>();        
    }
}