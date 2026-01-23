



class AssetLookupController : ControllerBase
{
    //private readonly IAssetService _assetService;

    //public AssetLookupController(IAssetService assetService)
    //{
    //    _assetService = assetService;
    //}

    [HttpGet("lookup")]
    public async Task<IActionResult> LookupAsset([FromQuery] string assetId)
    {
        var asset = await _assetService.GetAssetByIdAsync(assetId);
        if (asset == null)
        {
            return NotFound();
        }
        return Ok(asset);
    }
}