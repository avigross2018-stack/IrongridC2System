using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetsApi.DTOs
{
    public class CreateNewUnitDto
    {
        public string UnitName { get; set; } = "Unknown Unit";
        public string Sector { get; set; } = "General";
    }
}