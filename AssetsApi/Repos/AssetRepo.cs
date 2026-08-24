using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.Data;
using AssetsApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AssetsApi.Repos
{
    public class AssetRepo : IAssetRepo
    {
        private readonly AssetDbContext _dbContext;
        public AssetRepo(AssetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AssetByIdDto?> GetAssetByIdAsync(int id)
        {
            return await _dbContext.Assets
                .Select(a => new AssetByIdDto
                {
                    Id = a.Id,
                    UnitId = a.UnitId,
                    AssetSerial = a.AssetSerial,
                    AssetType = a.AssetType
                })
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}