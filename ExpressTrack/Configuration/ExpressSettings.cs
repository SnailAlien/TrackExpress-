namespace ExpressTrack.Configuration;

/// <summary>
/// 快递服务配置
/// </summary>
public class ExpressSettings
{
    public SFConfig SF { get; set; }
    public ZTOConfig ZTO { get; set; }
    public YDConfig YD { get; set; }
    public STOConfig STO { get; set; }
    public JTConfig JT { get; set; }
    public DBLConfig DBL { get; set; }

    /// <summary>
    /// 获取默认配置实例
    /// ⚠️ 请替换为您自己的开放平台配置信息！
    /// 各平台开放平台地址：
    /// - 顺丰：https://open.sf-express.com/
    /// - 中通：https://open.zto.com/
    /// - 韵达：https://open.yundaex.com/
    /// - 申通：https://open.sto.cn/
    /// - 极兔：https://open.jtexpress.com.cn/
    /// - 德邦：https://dpopen.deppon.com/
    /// </summary>
    public static ExpressSettings Default => new ExpressSettings
    {
        //  顺丰开放平台
        SF = new SFConfig
        {
            PartnerId = "YOUR_PARTNER_ID",
            Secret = "YOUR_SECRET_KEY",
            ServiceCode = "EXP_RECE_SEARCH_ROUTES"
        },
        // 中通开放平台
        ZTO = new ZTOConfig
        {
            AppKey = "YOUR_APP_KEY",
            AppSecret = "YOUR_APP_SECRET"
        },
        // 韵达开放平台
        YD = new YDConfig
        {
            AppKey = "YOUR_APP_KEY",
            AppSecret = "YOUR_APP_SECRET"
        },
        // 申通开放平台
        STO = new STOConfig
        {
            SecretKey = "YOUR_SECRET_KEY",
            FromAppkey = "YOUR_FROM_APPKEY",
            ToAppkey = "YOUR_TO_APPKEY"
        },
        // 极兔开放平台
        JT = new JTConfig
        {
            ApiAccount = "YOUR_API_ACCOUNT",
            PrivateKey = "YOUR_PRIVATE_KEY"
        },
        // 德邦开放平台
        DBL = new DBLConfig
        {
            AppKey = "YOUR_APP_KEY",
            CompanyCode = "YOUR_COMPANY_CODE"
        }
    };
}

public class SFConfig
{
    public string PartnerId { get; set; }
    public string Secret { get; set; }
    public string ServiceCode { get; set; }
}

public class ZTOConfig
{
    public string AppKey { get; set; }
    public string AppSecret { get; set; }
}

public class YDConfig
{
    public string AppKey { get; set; }
    public string AppSecret { get; set; }
}

public class STOConfig
{
    public string SecretKey { get; set; }
    public string FromAppkey { get; set; }
    public string ToAppkey { get; set; }
}

public class JTConfig
{
    public string ApiAccount { get; set; }
    public string PrivateKey { get; set; }
}

public class DBLConfig
{
    public string AppKey { get; set; }
    public string CompanyCode { get; set; }
}
