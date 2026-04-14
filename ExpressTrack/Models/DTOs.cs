namespace ExpressTrack.Models;

/// <summary>
/// 快递物流信息DTO
/// </summary>
public class ExpressTrackInfoDTO
{
    /// <summary>
    /// 快递单号
    /// </summary>
    public string ExpressNo { get; set; }

    /// <summary>
    /// 快递公司名称
    /// </summary>
    public string ExpressCompany { get; set; }

    /// <summary>
    /// 快递公司编码
    /// </summary>
    public string ExpressCode { get; set; }

    /// <summary>
    /// 物流轨迹列表
    /// </summary>
    public List<ExpressTrackDetail> Tracks { get; set; } = new List<ExpressTrackDetail>();

    /// <summary>
    /// 当前状态（对应Enum_Public_ExpressTrackState）
    /// </summary>
    public int? State { get; set; }

    /// <summary>
    /// 状态描述
    /// </summary>
    public string StateText { get; set; }

    /// <summary>
    /// 是否已签收
    /// </summary>
    public bool IsSigned { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime? LastUpdateTime { get; set; }
}

/// <summary>
/// 快递物流轨迹明细
/// </summary>
public class ExpressTrackDetail
{
    /// <summary>
    /// 时间
    /// </summary>
    public DateTime Time { get; set; }

    /// <summary>
    /// 格式化后的时间（用于界面显示）
    /// </summary>
    public string TimeFormatted => Time.ToString("yyyy-MM-dd HH:mm:ss");

    /// <summary>
    /// 轨迹内容
    /// </summary>
    public string Context { get; set; }

    /// <summary>
    /// 地点
    /// </summary>
    public string Location { get; set; }
}

/// <summary>
/// 批量查询快递物流信息请求
/// </summary>
public class ExpressTrackBatchRequest
{
    /// <summary>
    /// 快递查询请求DTO列表
    /// </summary>
    public List<ExpressTrackRequestDTO> RequestInfoList { get; set; }
}

/// <summary>
/// 快递查询请求DTO
/// </summary>
public class ExpressTrackRequestDTO
{
    /// <summary>
    /// 快递单号
    /// </summary>
    public string ExpressNo { get; set; }

    /// <summary>
    /// 手机号（部分快递公司需要，如顺丰、德邦等）
    /// </summary>
    public string PhoneNumber { get; set; }
}

/// <summary>
/// AI识别的快递公司信息
/// </summary>
public class ExpressCompanyInfo
{
    /// <summary>
    /// 快递公司编码
    /// </summary>
    public int? CompanyCode { get; set; }

    /// <summary>
    /// 匹配概率（0-100之间的整数）
    /// </summary>
    public int Probability { get; set; }

    /// <summary>
    /// 匹配理由
    /// </summary>
    public string Reason { get; set; }
}

/// <summary>
/// API统一响应结果
/// </summary>
public class ApiResult<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
}

/// <summary>
/// API统一响应结果（无数据）
/// </summary>
public class ApiResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
}
