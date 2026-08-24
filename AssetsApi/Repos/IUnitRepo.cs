using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.DTOs;
using AssetsApi.Models;

namespace AssetsApi.Repos
{
    public interface IUnitRepo
    {
        Task<Unit> CreateNewUnitAsync(CreateNewUnitDto unit);
        Task<IEnumerable<GetSummaryByUnit>> GetSummaryByUnitsAsync();
    }
}