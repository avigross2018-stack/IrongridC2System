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

        public async Task<Asset?> UpdateAssetAsync(UpdateAssetDto updateAsset, int id)
        {
            var exist = await GetAssetByIdAsync(id);
            if(exist == null)
                return null;
            
            var updated = new Asset
                {
                    Id = exist.Id,
                    UnitId = updateAsset.UnitId,
                    AssetSerial = updateAsset.AssetSerial,
                    AssetType = updateAsset.AssetType
                };
            
            
            exist.UnitId = updateAsset.UnitId;
            exist.AssetSerial = updateAsset.AssetSerial;
            exist.AssetType = updateAsset.AssetType;
            await _dbContext.SaveChangesAsync();
            return updated;
        }

        public async Task<bool> DeleteAssetAsync(int id)
        {
            var exist = await _dbContext.Assets.FirstOrDefaultAsync(a => a.Id == id);
            if(exist == null)
                return false;

            _dbContext.Assets.Remove(exist);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}