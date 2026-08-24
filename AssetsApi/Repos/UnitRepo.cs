using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.Data;
using AssetsApi.DTOs;
using AssetsApi.Models;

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
    }
}