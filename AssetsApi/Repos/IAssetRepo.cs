using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.DTOs;
using AssetsApi.Models;

namespace AssetsApi.Repos
{
    public interface IAssetRepo
    {
        Task<AssetByIdDto?> GetAssetByIdAsync(int id);
        Task<Asset?> UpdateAssetAsync(UpdateAssetDto updateAsset, int id);
        Task<bool> DeleteAssetAsync(int id);
        Task<IEnumerable<AllAssetsInfoDto>> GetAllAssetsInfo();
        Task<AllAssetsInfoDto?> GetAllAssetInfoById(int id);
        Task<IEnumerable<AllAssetsInfoDto>> FilterAssetsByStatus(string? status);
        Task<IEnumerable<CriticalAsstetsDto>> GetAllCriticalAssets();
        Task<IEnumerable<GetUnitInfoByUnitId>?> GetUnitInfoByUd(int unitId);
    }
}