using ExpressTrack.Models;
using ExpressTrack.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpressTrack.App.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpressTrackController : ControllerBase
{
    private readonly ExpressTrackService _expressTrackService;
    private readonly ILogger<ExpressTrackController> _logger;

    public ExpressTrackController(ExpressTrackService expressTrackService, ILogger<ExpressTrackController> logger)
    {
        _expressTrackService = expressTrackService;
        _logger = logger;
    }

    /// <summary>
    /// 查询快递物流信息
    /// </summary>
    /// <param name="request">快递查询请求</param>
    /// <returns>快递物流信息</returns>
    [HttpPost("track")]
    public async Task<ApiResult<ExpressTrackInfoDTO>> Track([FromBody] ExpressTrackRequestDTO request)
    {
        try
        {
            var result = await _expressTrackService.GetExpressTrackInfoAsync(request.ExpressNo, request.PhoneNumber);
            return new ApiResult<ExpressTrackInfoDTO>
            {
                Success = true,
                Message = "查询成功",
                Data = result
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning("查询快递 {ExpressNo} 失败: {Message}", request.ExpressNo, ex.Message);
            return new ApiResult<ExpressTrackInfoDTO>
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    /// <summary>
    /// 批量查询快递物流信息
    /// </summary>
    /// <param name="request">批量查询请求</param>
    /// <returns>快递物流信息列表</returns>
    [HttpPost("track/batch")]
    public async Task<ApiResult<List<ExpressTrackInfoDTO>>> TrackBatch([FromBody] ExpressTrackBatchRequest request)
    {
        try
        {
            var results = await _expressTrackService.GetExpressTrackInfoBatchAsync(request);
            return new ApiResult<List<ExpressTrackInfoDTO>>
            {
                Success = true,
                Message = "查询成功",
                Data = results
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning("批量查询快递失败: {Message}", ex.Message);
            return new ApiResult<List<ExpressTrackInfoDTO>>
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

}
