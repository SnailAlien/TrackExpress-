using System.Text;
using ExpressTrack.Configuration;
using ExpressTrack.Extensions;
using ExpressTrack.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ExpressTrack.Services;

/// <summary>
/// 快递物流查询服务
/// </summary>
public class ExpressTrackService
{
    private readonly ExpressSettings _settings;
    private readonly ILogger<ExpressTrackService> _logger;

    // 顺丰AccessToken缓存
    private string _sfAccessToken = "";
    private DateTime _sfAccessTokenExpireTime = DateTime.MinValue;

    public ExpressTrackService(ExpressSettings settings, ILogger<ExpressTrackService> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    #region 公共接口

    /// <summary>
    /// 查询单个快递单号物流信息
    /// </summary>
    public async Task<ExpressTrackInfoDTO> GetExpressTrackInfoAsync(string expressNo, string phoneNumber = "")
    {
        if (string.IsNullOrEmpty(expressNo))
            throw new Exception("快递单号不能为空");

        // 识别可能的快递公司（可能有多个匹配）
        var possibleCompanies = await IdentifyPossibleExpressCompaniesAsync(expressNo);

        // 并发调用所有可能快递公司的API，谁成功就是谁的
        var tasks = possibleCompanies.Select(c => CallExpressApiAsync(expressNo, c, phoneNumber)).ToList();
        var results = await Task.WhenAll(tasks);

        // 返回第一个成功的结果
        var res = results.FirstOrDefault(x => x != null && x.Tracks != null && x.Tracks.Any());

        if (res == null)
            throw new Exception("未查询到物流信息");

        return res;
    }

    /// <summary>
    /// 识别可能的快递公司列表
    /// </summary>
    public async Task<List<ExpressCompanyInfo>> IdentifyPossibleExpressCompaniesAsync(string expressNo)
    {
        await Task.CompletedTask;

        if (string.IsNullOrEmpty(expressNo))
            return new List<ExpressCompanyInfo>();

        var expressCompanyEnum = typeof(Enum_Public_ExpressCompany);
        var enumValues = Enum.GetValues(expressCompanyEnum);

        var companies = enumValues.Cast<Enum_Public_ExpressCompany>().Select(x => new ExpressCompanyInfo
        {
            CompanyCode = (int)x,
            Probability = 1,
            Reason = "--"
        }).ToList();

        return companies;
    }

    /// <summary>
    /// 批量查询快递物流信息
    /// </summary>
    public async Task<List<ExpressTrackInfoDTO>> GetExpressTrackInfoBatchAsync(ExpressTrackBatchRequest request)
    {
        if (request == null || request.RequestInfoList == null || !request.RequestInfoList.Any())
            throw new Exception("快递信息列表不能为空");

        var results = new List<ExpressTrackInfoDTO>();

        foreach (var RequestInfo in request.RequestInfoList)
        {
            try
            {
                var trackInfo = await GetExpressTrackInfoAsync(RequestInfo.ExpressNo, RequestInfo.PhoneNumber);
                results.Add(trackInfo);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("查询快递单号 {ExpressNo} 失败: {Message}", RequestInfo.ExpressNo, ex.Message);
            }
        }

        return results;
    }

    #endregion

    #region 快递API调用

    /// <summary>
    /// 根据快递公司调用对应的API
    /// </summary>
    private async Task<ExpressTrackInfoDTO> CallExpressApiAsync(string expressNo, ExpressCompanyInfo companyInfo, string phoneNumber = "")
    {
        try
        {
            switch (companyInfo.CompanyCode)
            {
                case (int)Enum_Public_ExpressCompany.SF:
                    return await CallSFApiAsync(expressNo, phoneNumber);
                case (int)Enum_Public_ExpressCompany.JD:
                    return await CallJDApiAsync(expressNo);
                case (int)Enum_Public_ExpressCompany.ZTO:
                    return await CallZTOApiAsync(expressNo, phoneNumber);
                case (int)Enum_Public_ExpressCompany.YTO:
                    return await CallYTOApiAsync(expressNo);
                case (int)Enum_Public_ExpressCompany.STO:
                    return await CallSTOApiAsync(expressNo);
                case (int)Enum_Public_ExpressCompany.YD:
                    return await CallYDApiAsync(expressNo);
                case (int)Enum_Public_ExpressCompany.JT:
                    return await CallJTApiAsync(expressNo, phoneNumber);
                case (int)Enum_Public_ExpressCompany.EMS:
                    return await CallEMSApiAsync(expressNo);
                case (int)Enum_Public_ExpressCompany.DBL:
                    return await CallDBLApiAsync(expressNo);
                default:
                    throw new Exception($"不支持的快递公司：{companyInfo.CompanyCode}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("调用快递公司 {CompanyCode} API失败: {Message}", companyInfo.CompanyCode, ex.Message);
            return null;
        }
    }

    #endregion

    #region 顺丰

    /// <summary>
    /// 获取顺丰AccessToken（带缓存）
    /// </summary>
    private async Task<string> GetSFAccessTokenAsync()
    {
        // 检查缓存是否有效（提前5分钟刷新）
        if (!string.IsNullOrEmpty(_sfAccessToken) && DateTime.Now.AddMinutes(5) < _sfAccessTokenExpireTime)
            return _sfAccessToken;

        try
        {
            var serverUrl = "https://sfapi.sf-express.com/oauth2/accessToken";

            using var client = new HttpClient();

            var formData = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "partnerID", _settings.SF.PartnerId },
                { "secret", _settings.SF.Secret },
                { "grantType", "password" }
            });

            var response = await client.PostAsync(serverUrl, formData);
            var responseContent = await response.Content.ReadAsStringAsync();

            var tokenResponse = JsonConvert.DeserializeObject<SFApiTokenResponse>(responseContent);

            if (tokenResponse != null && tokenResponse.code == "A1000" && !string.IsNullOrEmpty(tokenResponse.accessToken))
            {
                _sfAccessToken = tokenResponse.accessToken;
                _sfAccessTokenExpireTime = DateTime.Now.AddHours(2).AddMinutes(-5);
                return _sfAccessToken;
            }

            if (!string.IsNullOrEmpty(_sfAccessToken))
                return _sfAccessToken;

            return "";
        }
        catch (Exception)
        {
            if (!string.IsNullOrEmpty(_sfAccessToken))
                return _sfAccessToken;

            return "";
        }
    }

    /// <summary>
    /// 调用顺丰速运API
    /// </summary>
    private async Task<ExpressTrackInfoDTO> CallSFApiAsync(string expressNo, string phoneNumber = "")
    {
        try
        {
            var serverUrl = "https://bspgw.sf-express.com/std/service";

            var sfAccessToken = await GetSFAccessTokenAsync();
            var timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();

            var checkPhoneNo = "";
            if (!string.IsNullOrEmpty(phoneNumber) && phoneNumber.Length >= 4)
            {
                checkPhoneNo = phoneNumber.Substring(phoneNumber.Length - 4);
            }

            var msgData = "{\"language\":\"zh-CN\",\"trackingType\":1,\"trackingNumber\":[\"" + expressNo + "\"],\"methodType\":1,\"checkPhoneNo\":\"" + checkPhoneNo + "\"}";

            var rawStr = msgData + timestamp + _settings.SF.Secret;
            var encodedStr = Uri.EscapeDataString(rawStr);
            using var md5 = System.Security.Cryptography.MD5.Create();
            var md5Bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(encodedStr));
            var msgDigest = Convert.ToBase64String(md5Bytes);

            var requestID = Guid.NewGuid().ToString();

            using var client = new HttpClient();

            var formData = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "partnerID", _settings.SF.PartnerId },
                { "requestID", requestID },
                { "serviceCode", _settings.SF.ServiceCode },
                { "timestamp", timestamp },
                { "msgDigest", msgDigest },
                { "accessToken", sfAccessToken },
                { "msgData", msgData }
            });

            var response = await client.PostAsync(serverUrl, formData);
            var responseContent = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonConvert.DeserializeObject<SFApiResponse>(responseContent);

            if (apiResponse == null || string.IsNullOrEmpty(apiResponse.apiResultData))
                return null;

            var resultData = JsonConvert.DeserializeObject<SFApiResultData>(apiResponse.apiResultData);

            if (resultData == null || !resultData.success ||
                resultData.msgData == null || resultData.msgData.routeResps == null ||
                !resultData.msgData.routeResps.Any())
            {
                return null;
            }

            return ConvertSFApiToExpressTrack(resultData.msgData.routeResps.First());
        }
        catch (Exception ex)
        {
            _logger.LogWarning("顺丰API调用失败: {Message}", ex.Message);
            return null;
        }
    }

    private ExpressTrackInfoDTO ConvertSFApiToExpressTrack(SFApiRouteResp sfData)
    {
        var trackInfo = new ExpressTrackInfoDTO
        {
            ExpressNo = sfData.mailNo,
            ExpressCompany = "顺丰速运",
            ExpressCode = "SF",
            Tracks = new List<ExpressTrackDetail>(),
            LastUpdateTime = DateTime.Now
        };

        if (sfData.routes != null && sfData.routes.Any())
        {
            foreach (var route in sfData.routes)
            {
                if (DateTime.TryParseExact(route.acceptTime,
                    "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var trackTime))
                {
                    var detail = new ExpressTrackDetail
                    {
                        Time = trackTime,
                        Context = BuildSFTrackDescription(route),
                        Location = route.acceptAddress
                    };
                    trackInfo.Tracks.Add(detail);
                }
            }
            trackInfo.Tracks = trackInfo.Tracks.OrderByDescending(t => t.Time).ToList();
        }

        var isSigned = IsSFSigned(trackInfo.Tracks);
        trackInfo.IsSigned = isSigned;
        trackInfo.State = isSigned ? (int)Enum_Public_ExpressTrackState.Signed : (int)Enum_Public_ExpressTrackState.InTransit;
        trackInfo.StateText = isSigned ? "已签收" : "运输中";

        return trackInfo;
    }

    private string BuildSFTrackDescription(SFApiRoute route)
    {
        var description = route.remark;
        if (!string.IsNullOrEmpty(route.secondaryStatusName))
        {
            description = route.secondaryStatusName + "，" + description;
        }
        if (!string.IsNullOrEmpty(route.opCode))
        {
            description += "（" + route.opCode + "）";
        }
        return description;
    }

    private bool IsSFSigned(List<ExpressTrackDetail> tracks)
    {
        if (tracks == null || !tracks.Any())
            return false;
        return tracks.Any(t => t.Context != null && (t.Context.Contains("签收") || t.Context.Contains("已签收")));
    }

    #endregion

    #region 圆通

    private async Task<ExpressTrackInfoDTO> CallYTOApiAsync(string expressNo)
    {
        try
        {
            var serverUrl = "https://openuat.yto56test.com:6443/open/track_query_adapter/v1/lxcdMY/TEST";
            var method = "track_query_adapter";
            var v = "v1";
            var secret = "123456";

            var param = $"{{'NUMBER':'{expressNo}'}}";
            var timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
            var plainText = param + method + v + secret;

            using var md5 = System.Security.Cryptography.MD5.Create();
            var md5Bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(plainText));
            var sign = Convert.ToBase64String(md5Bytes);

            var requestBody = new
            {
                timestamp = timestamp,
                param = param,
                sign = sign,
                format = "JSON"
            };

            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(serverUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            var tracks = JsonConvert.DeserializeObject<List<YTOApiTrack>>(responseContent);

            if (tracks == null || !tracks.Any())
            {
                var errorResponse = JsonConvert.DeserializeObject<YTOApiResponse>(responseContent);
                if (errorResponse != null && errorResponse.code == "1001")
                    return null;
                return null;
            }

            return ConvertYTOApiToExpressTrack(tracks, expressNo);
        }
        catch
        {
            return null;
        }
    }

    private ExpressTrackInfoDTO ConvertYTOApiToExpressTrack(List<YTOApiTrack> ytoTracks, string expressNo)
    {
        var trackInfo = new ExpressTrackInfoDTO
        {
            ExpressNo = expressNo,
            ExpressCompany = "圆通速递",
            ExpressCode = "YTO",
            Tracks = new List<ExpressTrackDetail>(),
            LastUpdateTime = DateTime.Now
        };

        if (ytoTracks != null && ytoTracks.Any())
        {
            foreach (var track in ytoTracks)
            {
                if (DateTime.TryParseExact(track.uploadTime, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var trackTime))
                {
                    var detail = new ExpressTrackDetail
                    {
                        Time = trackTime,
                        Context = track.processInfo,
                        Location = BuildYTOLocation(track)
                    };
                    trackInfo.Tracks.Add(detail);
                }
            }
            trackInfo.Tracks = trackInfo.Tracks.OrderByDescending(t => t.Time).ToList();
        }

        var lastTrack = trackInfo.Tracks.FirstOrDefault();
        if (lastTrack != null)
        {
            trackInfo.IsSigned = lastTrack.Context.Contains("已签收");
            trackInfo.StateText = GetYTOStateText(lastTrack.Context, trackInfo.IsSigned);
            trackInfo.State = trackInfo.IsSigned ? (int)Enum_Public_ExpressTrackState.Signed : (int)Enum_Public_ExpressTrackState.InTransit;
        }

        return trackInfo;
    }

    private string BuildYTOLocation(YTOApiTrack track)
    {
        var locations = new List<string>();
        if (!string.IsNullOrEmpty(track.city))
            locations.Add(track.city);
        if (!string.IsNullOrEmpty(track.district))
            locations.Add(track.district);
        return string.Join("", locations.ToArray());
    }

    private string GetYTOStateText(string context, bool isSigned)
    {
        if (isSigned) return "已签收";
        if (context.Contains("揽收")) return "已揽件";
        if (context.Contains("派件") || context.Contains("正在派件")) return "派送中";
        if (context.Contains("到达")) return "运输中";
        return "在途中";
    }

    #endregion

    #region 韵达

    private async Task<ExpressTrackInfoDTO> CallYDApiAsync(string expressNo)
    {
        try
        {
            var serverUrl = "https://u-openapi.yundasys.com/openapi/outer/logictis/query";

            var requestBody = new YDApiRequest { mailno = expressNo };
            var sign = ($"{JsonConvert.SerializeObject(requestBody)}_{_settings.YD.AppSecret}").ToMD5String();
            var reqTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();

            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            client.DefaultRequestHeaders.TryAddWithoutValidation("app-key", _settings.YD.AppKey);
            client.DefaultRequestHeaders.TryAddWithoutValidation("sign", sign);
            client.DefaultRequestHeaders.TryAddWithoutValidation("req-time", reqTime.ToString());
            client.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");

            var response = await client.PostAsync(serverUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonConvert.DeserializeObject<YDApiResponse>(responseContent);

            if (!apiResponse.result || apiResponse.data == null)
                return null;

            return ConvertYDApiToExpressTrack(apiResponse.data);
        }
        catch
        {
            return null;
        }
    }

    private ExpressTrackInfoDTO ConvertYDApiToExpressTrack(YDApiData ydData)
    {
        var trackInfo = new ExpressTrackInfoDTO
        {
            ExpressNo = ydData.mailno,
            ExpressCompany = "韵达快递",
            ExpressCode = "YD",
            Tracks = new List<ExpressTrackDetail>(),
            LastUpdateTime = DateTime.Now
        };

        if (ydData.steps != null && ydData.steps.Any())
        {
            foreach (var step in ydData.steps)
            {
                if (DateTime.TryParseExact(step.time, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var trackTime))
                {
                    var detail = new ExpressTrackDetail
                    {
                        Time = trackTime,
                        Context = BuildTrackDescription(step),
                        Location = BuildLocation(step)
                    };
                    trackInfo.Tracks.Add(detail);
                }
            }
            trackInfo.Tracks = trackInfo.Tracks.OrderByDescending(t => t.Time).ToList();
        }

        var isSigned = IsYDSigned(ydData.status);
        trackInfo.IsSigned = isSigned;
        trackInfo.State = ConvertYDStateToEnumState(ydData.status);
        trackInfo.StateText = GetYDStateText(ydData.status);

        return trackInfo;
    }

    private string BuildTrackDescription(YDApiStep step)
    {
        var description = step.description;
        if (!string.IsNullOrEmpty(step.signer))
            description += $"，签收人：{step.signer}";
        if (!string.IsNullOrEmpty(step.phone))
            description += $"，电话：{MaskPhoneNumber(step.phone)}";
        if (!string.IsNullOrEmpty(step.station_name))
            description += $"，站点：{step.station_name}";
        return description;
    }

    private string BuildLocation(YDApiStep step)
    {
        var locations = new List<string>();
        if (!string.IsNullOrEmpty(step.city))
            locations.Add(step.city);
        if (!string.IsNullOrEmpty(step.next_city))
            locations.Add(step.next_city);
        return locations.Count > 0 ? string.Join(" -> ", locations) : step.station_name;
    }

    private bool IsYDSigned(string status) => status == "SIGNED";

    private int ConvertYDStateToEnumState(string ydStatus)
    {
        return ydStatus switch
        {
            "SIGNED" => (int)Enum_Public_ExpressTrackState.Signed,
            "GOT" => (int)Enum_Public_ExpressTrackState.PickedUp,
            "TRANSIT" => (int)Enum_Public_ExpressTrackState.InTransit,
            "SIGNFAIL" => (int)Enum_Public_ExpressTrackState.Problem,
            "RETURN" => (int)Enum_Public_ExpressTrackState.ReturnBack,
            _ => (int)Enum_Public_ExpressTrackState.InTransit
        };
    }

    private string GetYDStateText(string ydStatus)
    {
        return ydStatus switch
        {
            "GOT" => "已揽件",
            "TRANSIT" => "运输中",
            "SIGNED" => "已签收",
            "RETURN" => "退回件",
            "SIGNFAIL" => "异常签收",
            _ => "在途中"
        };
    }

    #endregion

    #region 中通

    private async Task<ExpressTrackInfoDTO> CallZTOApiAsync(string expressNo, string phoneNumber = "")
    {
        try
        {
            var serverUrl = "https://japi.zto.com/zto.merchant.waybill.track.query";

            if (string.IsNullOrEmpty(phoneNumber))
                return null;

            var jsonBody = "{\"billCode\":\"" + expressNo + "\",\"mobilePhone\":\"" + phoneNumber + "\"}";
            var rawStr = jsonBody + _settings.ZTO.AppSecret;
            using var md5 = System.Security.Cryptography.MD5.Create();
            var md5Bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(rawStr));
            var digest = Convert.ToBase64String(md5Bytes);

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("x-appKey", _settings.ZTO.AppKey);
            client.DefaultRequestHeaders.Add("x-dataDigest", digest);

            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(serverUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonConvert.DeserializeObject<ZTOApiResponse>(responseContent);

            if (apiResponse == null || !apiResponse.status || apiResponse.result == null || !apiResponse.result.Any())
                return null;

            return ConvertZTOApiToExpressTrack(apiResponse.result);
        }
        catch
        {
            return null;
        }
    }

    private ExpressTrackInfoDTO ConvertZTOApiToExpressTrack(List<ZTOApiTrack> ztoTracks)
    {
        var trackInfo = new ExpressTrackInfoDTO
        {
            ExpressNo = ztoTracks.First().billCode,
            ExpressCompany = "中通快递",
            ExpressCode = "ZTO",
            Tracks = new List<ExpressTrackDetail>(),
            LastUpdateTime = DateTime.Now
        };

        if (ztoTracks != null && ztoTracks.Any())
        {
            foreach (var track in ztoTracks)
            {
                var trackTime = DateTimeOffset.FromUnixTimeMilliseconds(track.scanDate).LocalDateTime;
                var detail = new ExpressTrackDetail
                {
                    Time = trackTime,
                    Context = BuildZTOTrackDescription(track),
                    Location = BuildZTOLocation(track)
                };
                trackInfo.Tracks.Add(detail);
            }
            trackInfo.Tracks = trackInfo.Tracks.OrderByDescending(t => t.Time).ToList();
        }

        var isSigned = IsZTOSigned(ztoTracks);
        trackInfo.IsSigned = isSigned;
        trackInfo.State = isSigned ? (int)Enum_Public_ExpressTrackState.Signed : (int)Enum_Public_ExpressTrackState.InTransit;
        trackInfo.StateText = isSigned ? "已签收" : "运输中";

        return trackInfo;
    }

    private string BuildZTOTrackDescription(ZTOApiTrack track)
    {
        var description = track.desc;
        if (!string.IsNullOrEmpty(track.operateUser))
            description += "，操作员：" + track.operateUser;
        if (!string.IsNullOrEmpty(track.operateUserPhone))
            description += "，电话：" + MaskPhoneNumber(track.operateUserPhone);
        if (!string.IsNullOrEmpty(track.signMan) && track.signMan != "N/A")
            description += "，签收人：" + track.signMan;
        return description;
    }

    private string BuildZTOLocation(ZTOApiTrack track)
    {
        var site = track.scanSite;
        if (site == null) return "";
        var locations = new List<string>();
        if (!string.IsNullOrEmpty(site.prov))
            locations.Add(site.prov);
        if (!string.IsNullOrEmpty(site.city))
            locations.Add(site.city);
        return locations.Count > 0 ? string.Join("", locations) : site.name;
    }

    private bool IsZTOSigned(List<ZTOApiTrack> tracks) =>
        tracks != null && tracks.Any(t => t.scanType == "SIGNED" || t.scanType == "签收");

    #endregion

    #region 申通

    private async Task<ExpressTrackInfoDTO> CallSTOApiAsync(string expressNo)
    {
        try
        {
            var serverUrl = "https://cloudinter-linkgateway.sto.cn/gateway/link.do";
            var api_name = "STO_TRACE_QUERY_COMMON";

            var content = "{\"waybillNoList\":[\"" + expressNo + "\"]}";
            var rawStr = content + _settings.STO.SecretKey;
            using var md5 = System.Security.Cryptography.MD5.Create();
            var md5Bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(rawStr));
            var data_digest = Convert.ToBase64String(md5Bytes);

            using var client = new HttpClient();
            var formData = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "content", content },
                { "data_digest", data_digest },
                { "api_name", api_name },
                { "from_appkey", _settings.STO.FromAppkey },
                { "from_code", _settings.STO.FromAppkey },
                { "to_appkey", _settings.STO.ToAppkey },
                { "to_code", _settings.STO.ToAppkey }
            });

            var response = await client.PostAsync(serverUrl, formData);
            var responseContent = await response.Content.ReadAsStringAsync();

            var testParse = JsonConvert.DeserializeObject<STOApiResponse>(responseContent);
            if (testParse == null)
                return null;

            var apiResponse = testParse;

            if (apiResponse.success != "true" || apiResponse.data == null)
                return null;

            List<STOApiTrack> stoTracks = null;
            if (apiResponse.data.TryGetValue(expressNo, out stoTracks) == false)
            {
                var firstEntry = apiResponse.data.FirstOrDefault();
                if (firstEntry.Value != null && firstEntry.Value.Any())
                    stoTracks = firstEntry.Value;
            }

            if (stoTracks == null || !stoTracks.Any())
                return null;

            return ConvertSTOApiToExpressTrack(stoTracks, expressNo);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("申通快递查询异常：{Message}", ex.Message);
            return null;
        }
    }

    private ExpressTrackInfoDTO ConvertSTOApiToExpressTrack(List<STOApiTrack> stoTracks, string expressNo)
    {
        var trackInfo = new ExpressTrackInfoDTO
        {
            ExpressNo = expressNo,
            ExpressCompany = "申通快递",
            ExpressCode = "STO",
            Tracks = new List<ExpressTrackDetail>(),
            LastUpdateTime = DateTime.Now
        };

        if (stoTracks != null && stoTracks.Any())
        {
            foreach (var track in stoTracks)
            {
                if (DateTime.TryParseExact(track.opTime, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var trackTime))
                {
                    var detail = new ExpressTrackDetail
                    {
                        Time = trackTime,
                        Context = BuildSTOTrackDescription(track),
                        Location = BuildSTOLocation(track)
                    };
                    trackInfo.Tracks.Add(detail);
                }
            }
            trackInfo.Tracks = trackInfo.Tracks.OrderByDescending(t => t.Time).ToList();
        }

        var isSigned = IsSTOSigned(stoTracks);
        trackInfo.IsSigned = isSigned;
        trackInfo.State = isSigned ? (int)Enum_Public_ExpressTrackState.Signed : (int)Enum_Public_ExpressTrackState.InTransit;
        trackInfo.StateText = isSigned ? "已签收" : "运输中";

        return trackInfo;
    }

    private string BuildSTOTrackDescription(STOApiTrack track)
    {
        var description = track.memo;
        if (!string.IsNullOrEmpty(track.scanType))
            description = track.scanType + description;
        if (!string.IsNullOrEmpty(track.signoffPeople) && track.signoffPeople != "本人")
            description += "，签收人：" + track.signoffPeople;
        else if (!string.IsNullOrEmpty(track.signoffPeople) && track.signoffPeople == "本人")
            description += "，本人签收";
        if (!string.IsNullOrEmpty(track.bizEmpName))
            description += "，业务员：" + track.bizEmpName;
        if (!string.IsNullOrEmpty(track.bizEmpPhone))
            description += "，" + MaskPhoneNumber(track.bizEmpPhone);
        if (!string.IsNullOrEmpty(track.weight) && track.weight != "0.0")
            description += "，重量：" + track.weight + "kg";
        if (!string.IsNullOrEmpty(track.nextOrgName))
            description += "，下一站：" + track.nextOrgName;
        if (!string.IsNullOrEmpty(track.opOrgTel))
            description += "，联系电话：" + track.opOrgTel;
        return description;
    }

    private string BuildSTOLocation(STOApiTrack track)
    {
        var locations = new List<string>();
        if (!string.IsNullOrEmpty(track.opOrgProvinceName))
            locations.Add(track.opOrgProvinceName);
        if (!string.IsNullOrEmpty(track.opOrgCityName))
            locations.Add(track.opOrgCityName);
        return locations.Count > 0 ? string.Join("", locations) : track.opOrgName;
    }

    private bool IsSTOSigned(List<STOApiTrack> tracks) =>
        tracks != null && tracks.Any(t => t.scanType != null && (t.scanType.Contains("签收") || t.scanType == "客户签收"));

    #endregion

    #region 极兔

    private async Task<ExpressTrackInfoDTO> CallJTApiAsync(string expressNo, string phoneNumber = "")
    {
        try
        {
            var serverUrl = "https://openapi.jtexpress.com.cn/webopenplatformapi/api/logistics/trace";
            var timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();

            var mobile = "";
            if (!string.IsNullOrEmpty(phoneNumber) && phoneNumber.Length >= 4)
                mobile = phoneNumber.Substring(phoneNumber.Length - 4);

            var bizContent = "{\"verificationType\":2,\"traceQueryInfo\":[{\"billCode\":\"" + expressNo + "\",\"mobile\":\"" + mobile + "\"}]}";
            var rawStr = bizContent + _settings.JT.PrivateKey;
            using var md5 = System.Security.Cryptography.MD5.Create();
            var md5Bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(rawStr));
            var digest = Convert.ToBase64String(md5Bytes);

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("apiAccount", _settings.JT.ApiAccount);
            client.DefaultRequestHeaders.Add("timestamp", timestamp.ToString());
            client.DefaultRequestHeaders.Add("digest", digest);

            var formData = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "bizContent", bizContent }
            });

            var response = await client.PostAsync(serverUrl, formData);
            var responseContent = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonConvert.DeserializeObject<JTApiResponse>(responseContent);

            if (apiResponse == null || apiResponse.code != "1" || apiResponse.data == null || !apiResponse.data.Any())
                return null;

            return ConvertJTApiToExpressTrack(apiResponse.data.First());
        }
        catch
        {
            return null;
        }
    }

    private ExpressTrackInfoDTO ConvertJTApiToExpressTrack(JTApiData jtData)
    {
        var trackInfo = new ExpressTrackInfoDTO
        {
            ExpressNo = jtData.billCode,
            ExpressCompany = "极兔速递",
            ExpressCode = "JT",
            Tracks = new List<ExpressTrackDetail>(),
            LastUpdateTime = DateTime.Now
        };

        if (jtData.details != null && jtData.details.Any())
        {
            foreach (var detail in jtData.details)
            {
                if (DateTime.TryParseExact(detail.scanTime, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var trackTime))
                {
                    var trackDetail = new ExpressTrackDetail
                    {
                        Time = trackTime,
                        Context = BuildJTTrackDescription(detail),
                        Location = BuildJTLocation(detail)
                    };
                    trackInfo.Tracks.Add(trackDetail);
                }
            }
            trackInfo.Tracks = trackInfo.Tracks.OrderByDescending(t => t.Time).ToList();
        }

        var isSigned = IsJTSigned(trackInfo.Tracks);
        trackInfo.IsSigned = isSigned;
        trackInfo.State = isSigned ? (int)Enum_Public_ExpressTrackState.Signed : (int)Enum_Public_ExpressTrackState.InTransit;
        trackInfo.StateText = isSigned ? "已签收" : "运输中";

        return trackInfo;
    }

    private string BuildJTTrackDescription(JTApiDetail detail)
    {
        var description = detail.desc;
        if (!string.IsNullOrEmpty(detail.staffName))
            description += $"，业务员：{detail.staffName}";
        if (!string.IsNullOrEmpty(detail.staffContact))
            description += $"，电话：{MaskPhoneNumber(detail.staffContact)}";
        if (!string.IsNullOrEmpty(detail.scanNetworkName))
            description += $"，{detail.scanNetworkName}";
        if (!string.IsNullOrEmpty(detail.pickCode))
            description += "，取件码：" + detail.pickCode + "；";
        if (!string.IsNullOrEmpty(detail.signByOthersName))
            description += "，代收：" + detail.signByOthersName;
        return description;
    }

    private string BuildJTLocation(JTApiDetail detail)
    {
        var locations = new List<string>();
        if (!string.IsNullOrEmpty(detail.scanNetworkProvince))
            locations.Add(detail.scanNetworkProvince);
        if (!string.IsNullOrEmpty(detail.scanNetworkCity))
            locations.Add(detail.scanNetworkCity);
        if (!string.IsNullOrEmpty(detail.scanNetworkArea))
            locations.Add(detail.scanNetworkArea);
        return locations.Count > 0 ? string.Join("", locations) : detail.scanNetworkName;
    }

    private bool IsJTSigned(List<ExpressTrackDetail> tracks) =>
        tracks != null && tracks.Any(t => t.Context != null && t.Context.Contains("签收"));

    #endregion

    #region 德邦

    private async Task<ExpressTrackInfoDTO> CallDBLApiAsync(string expressNo)
    {
        try
        {
            var serverUrl = "https://dpapi.deppon.com/dop-interface-sync/standard-query/newTraceQuery.action";
            var timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();
            var @params = "{\"mailNo\":\"" + expressNo + "\"}";

            var plainText = @params + _settings.DBL.AppKey + timestamp;
            using var md5 = System.Security.Cryptography.MD5.Create();
            var md5Bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(plainText));
            var md5HexStr = BitConverter.ToString(md5Bytes).Replace("-", "").ToLower();
            var digest = Convert.ToBase64String(Encoding.UTF8.GetBytes(md5HexStr));

            using var client = new HttpClient();
            var formData = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "timestamp", timestamp },
                { "digest", digest },
                { "params", @params },
                { "companyCode", _settings.DBL.CompanyCode }
            });

            var response = await client.PostAsync(serverUrl, formData);
            var responseContent = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonConvert.DeserializeObject<DBLApiResponse>(responseContent);

            if (apiResponse == null || apiResponse.result != "true" ||
                apiResponse.responseParam == null ||
                apiResponse.responseParam.trace_list == null ||
                !apiResponse.responseParam.trace_list.Any())
            {
                return null;
            }

            return ConvertDBLApiToExpressTrack(apiResponse.responseParam);
        }
        catch
        {
            return null;
        }
    }

    private ExpressTrackInfoDTO ConvertDBLApiToExpressTrack(DBLApiResponseParam dbpData)
    {
        var trackInfo = new ExpressTrackInfoDTO
        {
            ExpressNo = dbpData.tracking_number,
            ExpressCompany = "德邦快递",
            ExpressCode = "DBL",
            Tracks = new List<ExpressTrackDetail>(),
            LastUpdateTime = DateTime.Now
        };

        if (dbpData.trace_list != null && dbpData.trace_list.Any())
        {
            foreach (var track in dbpData.trace_list)
            {
                if (DateTime.TryParseExact(track.time, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var trackTime))
                {
                    var detail = new ExpressTrackDetail
                    {
                        Time = trackTime,
                        Context = BuildDBLTrackDescription(track),
                        Location = BuildDBLLocation(track)
                    };
                    trackInfo.Tracks.Add(detail);
                }
            }
            trackInfo.Tracks = trackInfo.Tracks.OrderByDescending(t => t.Time).ToList();
        }

        var isSigned = IsDBLSigned(dbpData.trace_list);
        trackInfo.IsSigned = isSigned;
        trackInfo.State = isSigned ? (int)Enum_Public_ExpressTrackState.Signed : (int)Enum_Public_ExpressTrackState.InTransit;
        trackInfo.StateText = isSigned ? "已签收" : "运输中";

        return trackInfo;
    }

    private string BuildDBLTrackDescription(DBLApiTrack track)
    {
        var description = track.description;
        if (!string.IsNullOrEmpty(track.site))
            description += "，" + track.site;
        return description;
    }

    private string BuildDBLLocation(DBLApiTrack track) =>
        string.IsNullOrEmpty(track.city) ? (track.site ?? "") : track.city;

    private bool IsDBLSigned(List<DBLApiTrack> tracks) =>
        tracks != null && tracks.Any(t => t.status == "SIGNED");

    #endregion

    #region 京东、邮政（占位实现）

    private Task<ExpressTrackInfoDTO> CallJDApiAsync(string expressNo)
    {
        _logger.LogInformation("京东物流API暂未集成");
        return Task.FromResult<ExpressTrackInfoDTO>(null);
    }

    private Task<ExpressTrackInfoDTO> CallEMSApiAsync(string expressNo)
    {
        _logger.LogInformation("邮政快递API暂未集成");
        return Task.FromResult<ExpressTrackInfoDTO>(null);
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 隐藏电话号码中间部分
    /// </summary>
    private string MaskPhoneNumber(string phone)
    {
        if (string.IsNullOrEmpty(phone) || phone.Length < 7)
            return phone;
        return phone.Substring(0, 3) + "****" + phone.Substring(phone.Length - 4);
    }

    #endregion
}
