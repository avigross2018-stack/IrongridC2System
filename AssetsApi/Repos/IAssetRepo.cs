using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.DTOs;

namespace AssetsApi.Repos
{
    public interface IAssetRepo
    {
        Task<AssetByIdDto?> GetAssetByIdAsync(int id);
    }
}