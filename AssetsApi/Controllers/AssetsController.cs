using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.DTOs;
using AssetsApi.Repos;
using Microsoft.AspNetCore.Mvc;

namespace AssetsApi.Controllers
{
    [ApiController]
    [Route("api/assets")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetRepo _assetRepo;
        private readonly IUnitRepo _unitRepo;
        public AssetsController(
            IAssetRepo assetRepo,
            IUnitRepo  unitRepo    
        )
        {
            _assetRepo = assetRepo;
            _unitRepo = unitRepo;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetByIdDto>> GetAssetById(int id)
        {
            var exist = await _assetRepo.GetAssetByIdAsync(id);
            if(exist == null)
                return NotFound();

            return Ok(exist);
        }

        [HttpPost("units")]
        public async Task<IActionResult> CreateNewUnit(CreateNewUnitDto newUnit)
        {
            await _unitRepo.CreateNewUnitAsync(newUnit);
            return StatusCode(201);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateAssetDto>> UpdateAsset(UpdateAssetDto updateAsset, int id)
        {
            var success = await _assetRepo.UpdateAssetAsync(updateAsset, id);
            if(success == null)
                return NotFound();

            return Ok(success);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            var success = await _assetRepo.DeleteAssetAsync(id);
            if(!success)
                return NotFound();

            return NoContent();
        }

    }
}