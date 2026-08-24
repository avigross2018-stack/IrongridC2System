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
            var exist =  await _dbContext.Assets.FindAsync(id);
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

        public async Task<IEnumerable<AllAssetsInfoDto>> GetAllAssetsInfo()
        {
            return await _dbContext.AssetLiveStatus
                .Select(a => new AllAssetsInfoDto
                {
                    AssetId = a.AssetId,
                    AssetType = a.AssetType,
                    RawValue = a.RawValue,
                    ProcessedStatus = a.ProcessedStatus,
                    IsVerified = a.IsVerified,
                    LastUpdate = a.LastUpdate,
                    UnitId = a.Asset.UnitId,
                    AssetSerial = a.Asset.AssetSerial
                }).ToListAsync();
        }

        public async Task<AllAssetsInfoDto?> GetAllAssetInfoById(int id)
        {
            return await _dbContext.AssetLiveStatus
                .Select(a => new AllAssetsInfoDto
                {
                    AssetId = a.AssetId,
                    AssetType = a.AssetType,
                    RawValue = a.RawValue,
                    ProcessedStatus = a.ProcessedStatus,
                    IsVerified = a.IsVerified,
                    LastUpdate = a.LastUpdate,
                    UnitId = a.Asset.UnitId,
                    AssetSerial = a.Asset.AssetSerial
                }).FirstOrDefaultAsync(a => a.AssetId == id);
        }

        public async Task<IEnumerable<AllAssetsInfoDto>> FilterAssetsByStatus(string status)
        {
            return await _dbContext.AssetLiveStatus
                .Where(a => a.ProcessedStatus == status)
                .Select(a => new AllAssetsInfoDto
                {
                    AssetId = a.AssetId,
                    AssetType = a.AssetType,
                    RawValue = a.RawValue,
                    ProcessedStatus = a.ProcessedStatus,
                    IsVerified = a.IsVerified,
                    LastUpdate = a.LastUpdate,
                    UnitId = a.Asset.UnitId,
                    AssetSerial = a.Asset.AssetSerial
                }).ToListAsync();
        }

        public async Task<IEnumerable<CriticalAsstetsDto>> GetAllCriticalAssets()
        {
            return await _dbContext.AssetLiveStatus
                .Where(a => a.ProcessedStatus == "Warning" || a.IsVerified == false)
                .Select(a => new CriticalAsstetsDto
                {
                    AssetId = a.AssetId,
                    AssetSerial = a.Asset.AssetSerial,
                    AssetType = a.AssetType,
                    UnitName = a.Asset.Unit.UnitName,
                    Sector = a.Asset.Unit.Sector,
                    ProcessedStatus = a.ProcessedStatus,
                    IsVerified = a.IsVerified,
                    LastUpdate = a.LastUpdate
                }).ToListAsync();
        }

        public async Task<IEnumerable<GetUnitInfoByUnitId>?> GetUnitInfoByUd(int unitId)
        {
            var exist = await _dbContext.Units.FirstOrDefaultAsync(u => u.Id == unitId);
            if(exist == null)
                return null;
            return await _dbContext.AssetLiveStatus
                .Where(a => a.Asset.UnitId == unitId)
                .Select(a => new GetUnitInfoByUnitId
                {
                    AssetId = a.AssetId,
                    AssetSerial = a.Asset.AssetSerial,
                    AssetType = a.AssetType,
                    ProcessedStatus = a.ProcessedStatus,
                    IsVerified = a.IsVerified,
                    LastUpdate = a.LastUpdate
                }).ToListAsync();
                
        }
    }
}