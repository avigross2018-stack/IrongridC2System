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
    [Route("api/assets-status")]
    public class AssetsStatusController : ControllerBase
    {
        private readonly IAssetRepo _assetRepo;
        public AssetsStatusController(IAssetRepo assetRepo)
        {
            _assetRepo = assetRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AllAssetsInfoDto>>> GetAllAssetsinfo()
        {
            return Ok(await _assetRepo.GetAllAssetsInfo());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AllAssetsInfoDto>> GetAssetInfoById(int id)
        {
            var exist = await _assetRepo.GetAllAssetInfoById(id);
            if(exist == null)
                return NotFound();

            return Ok(exist);
        }

        [HttpGet("status")]
        public async Task<ActionResult<IEnumerable<AllAssetsInfoDto>>> FilterAsseteByStatus([FromQuery]string status)
        {
            return Ok(await _assetRepo.FilterAssetsByStatus(status));
        }
    }
}