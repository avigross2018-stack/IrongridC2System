using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.Data;
using AssetsApi.DTOs;
using AssetsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetsApi.Repos
{
    public class UnitRepo : IUnitRepo
    {
        private readonly AssetDbContext _dbContext;
        public UnitRepo(AssetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Unit> CreateNewUnitAsync(CreateNewUnitDto unit)
        {
            var newUnit = new Unit
            {
                UnitName = unit.UnitName,
                Sector = unit.Sector
            };
            
            var query = _dbContext.Units
                .AddAsync(newUnit);

            await _dbContext.SaveChangesAsync();
            return newUnit;
        }

        public async Task<IEnumerable<GetSummaryByUnit>> GetSummaryByUnitsAsync()
        {
            var query = await _dbContext.AssetLiveStatus
                .Select(a => new GetSummaryByUnit
                {
                    UnitId = a.Asset.Unit.Id,
                    UnitName = a.Asset.Unit.UnitName,
                    Sector = a.Asset.Unit.Sector,
                    TotalAssets = a.Asset.Unit.Assets.Count,
                    StableAssets = a.Asset.Unit.Assets.Count(a => a.AssetLive.ProcessedStatus == "Stable"),
                    WarningAssets = a.Asset.Unit.Assets.Count(a => a.AssetLive.ProcessedStatus == "Warning"),
                    UnverifiedAssets = a.Asset.Unit.Assets.Count(a => a.AssetLive.IsVerified == false)
                }).ToListAsync();
            
            return query;
        }
    }
}