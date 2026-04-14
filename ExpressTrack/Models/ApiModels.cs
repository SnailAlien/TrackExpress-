namespace ExpressTrack.Models;

#region 顺丰API模型

/// <summary>
/// 顺丰获取Token响应
/// </summary>
public class SFApiTokenResponse
{
    public string accessToken { get; set; }
    public string tokenType { get; set; }
    public string expiresIn { get; set; }
    public string code { get; set; }
    public string msg { get; set; }
}

/// <summary>
/// 顺丰API响应
/// </summary>
public class SFApiResponse
{
    public string apiResultData { get; set; }
}

/// <summary>
/// 顺丰API结果数据
/// </summary>
public class SFApiResultData
{
    public bool success { get; set; }
    public string errorCode { get; set; }
    public string errorMessage { get; set; }
    public SFApiMsgData msgData { get; set; }
}

/// <summary>
/// 顺丰消息数据
/// </summary>
public class SFApiMsgData
{
    public List<SFApiRouteResp> routeResps { get; set; }
}

/// <summary>
/// 顺丰路由响应
/// </summary>
public class SFApiRouteResp
{
    public string mailNo { get; set; }
    public List<SFApiRoute> routes { get; set; }
}

/// <summary>
/// 顺丰路由
/// </summary>
public class SFApiRoute
{
    public string acceptTime { get; set; }
    public string acceptAddress { get; set; }
    public string opCode { get; set; }
    public string remark { get; set; }
    public string secondaryStatusName { get; set; }
}

#endregion

#region 圆通API模型

/// <summary>
/// 圆通API响应
/// </summary>
public class YTOApiResponse
{
    public string code { get; set; }
    public string msg { get; set; }
}

/// <summary>
/// 圆通API轨迹
/// </summary>
public class YTOApiTrack
{
    public string uploadTime { get; set; }
    public string processInfo { get; set; }
    public string city { get; set; }
    public string district { get; set; }
}

#endregion

#region 韵达API模型

/// <summary>
/// 韵达API请求
/// </summary>
public class YDApiRequest
{
    public string mailno { get; set; }
}

/// <summary>
/// 韵达API响应
/// </summary>
public class YDApiResponse
{
    public bool result { get; set; }
    public string code { get; set; }
    public string message { get; set; }
    public YDApiData data { get; set; }
}

/// <summary>
/// 韵达数据
/// </summary>
public class YDApiData
{
    public string mailno { get; set; }
    public string status { get; set; }
    public List<YDApiStep> steps { get; set; }
}

/// <summary>
/// 韵达轨迹步骤
/// </summary>
public class YDApiStep
{
    public string time { get; set; }
    public string description { get; set; }
    public string city { get; set; }
    public string next_city { get; set; }
    public string signer { get; set; }
    public string phone { get; set; }
    public string station_name { get; set; }
}

#endregion

#region 中通API模型

/// <summary>
/// 中通API响应
/// </summary>
public class ZTOApiResponse
{
    public bool status { get; set; }
    public string message { get; set; }
    public List<ZTOApiTrack> result { get; set; }
}

/// <summary>
/// 中通API轨迹
/// </summary>
public class ZTOApiTrack
{
    public long scanDate { get; set; }
    public string desc { get; set; }
    public string scanType { get; set; }
    public string operateUser { get; set; }
    public string operateUserPhone { get; set; }
    public string signMan { get; set; }
    public string billCode { get; set; }
    public ZTOApiSite scanSite { get; set; }
}

/// <summary>
/// 中通站点
/// </summary>
public class ZTOApiSite
{
    public string name { get; set; }
    public string prov { get; set; }
    public string city { get; set; }
}

#endregion

#region 申通API模型

/// <summary>
/// 申通API响应
/// </summary>
public class STOApiResponse
{
    public string success { get; set; }
    public string message { get; set; }
    public Dictionary<string, List<STOApiTrack>> data { get; set; }
}

/// <summary>
/// 申通API轨迹
/// </summary>
public class STOApiTrack
{
    public string opTime { get; set; }
    public string scanType { get; set; }
    public string memo { get; set; }
    public string signoffPeople { get; set; }
    public string bizEmpName { get; set; }
    public string bizEmpPhone { get; set; }
    public string weight { get; set; }
    public string nextOrgName { get; set; }
    public string opOrgTel { get; set; }
    public string opOrgName { get; set; }
    public string opOrgProvinceName { get; set; }
    public string opOrgCityName { get; set; }
}

#endregion

#region 极兔API模型

/// <summary>
/// 极兔API响应
/// </summary>
public class JTApiResponse
{
    public string code { get; set; }
    public string message { get; set; }
    public List<JTApiData> data { get; set; }
}

/// <summary>
/// 极兔数据
/// </summary>
public class JTApiData
{
    public string billCode { get; set; }
    public List<JTApiDetail> details { get; set; }
}

/// <summary>
/// 极兔轨迹明细
/// </summary>
public class JTApiDetail
{
    public string scanTime { get; set; }
    public string desc { get; set; }
    public string staffName { get; set; }
    public string staffContact { get; set; }
    public string scanNetworkName { get; set; }
    public string scanNetworkProvince { get; set; }
    public string scanNetworkCity { get; set; }
    public string scanNetworkArea { get; set; }
    public string pickCode { get; set; }
    public string signByOthersName { get; set; }
}

#endregion

#region 德邦API模型

/// <summary>
/// 德邦API响应
/// </summary>
public class DBLApiResponse
{
    public string result { get; set; }
    public string reason { get; set; }
    public DBLApiResponseParam responseParam { get; set; }
}

/// <summary>
/// 德邦响应参数
/// </summary>
public class DBLApiResponseParam
{
    public string tracking_number { get; set; }
    public List<DBLApiTrack> trace_list { get; set; }
}

/// <summary>
/// 德邦轨迹
/// </summary>
public class DBLApiTrack
{
    public string time { get; set; }
    public string status { get; set; }
    public string description { get; set; }
    public string site { get; set; }
    public string city { get; set; }
}

#endregion
