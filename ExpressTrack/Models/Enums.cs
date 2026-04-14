using System.ComponentModel;

namespace ExpressTrack.Models;

/// <summary>
/// 快递公司枚举
/// </summary>
public enum Enum_Public_ExpressCompany
{
    /// <summary>
    /// 顺丰速运
    /// </summary>
    [Description("顺丰速运")]
    SF = 1,
    /// <summary>
    /// 京东物流
    /// </summary>
    [Description("京东物流")]
    JD = 2,
    /// <summary>
    /// 中通快递
    /// </summary>
    [Description("中通快递")]
    ZTO = 3,
    /// <summary>
    /// 圆通速递
    /// </summary>
    [Description("圆通速递")]
    YTO = 4,
    /// <summary>
    /// 申通快递
    /// </summary>
    [Description("申通快递")]
    STO = 5,
    /// <summary>
    /// 韵达快递
    /// </summary>
    [Description("韵达快递")]
    YD = 6,
    /// <summary>
    /// 极兔速递
    /// </summary>
    [Description("极兔速递")]
    JT = 7,
    /// <summary>
    /// 邮政快递
    /// </summary>
    [Description("邮政快递")]
    EMS = 8,
    /// <summary>
    /// 德邦快递
    /// </summary>
    [Description("德邦快递")]
    DBL = 9
}

/// <summary>
/// 快递物流状态枚举
/// </summary>
public enum Enum_Public_ExpressTrackState
{
    /// <summary>
    /// 在途中
    /// </summary>
    [Description("在途中")]
    InTransit = 0,
    /// <summary>
    /// 已揽收
    /// </summary>
    [Description("已揽收")]
    PickedUp = 1,
    /// <summary>
    /// 疑难
    /// </summary>
    [Description("疑难")]
    Problem = 2,
    /// <summary>
    /// 已签收
    /// </summary>
    [Description("已签收")]
    Signed = 3,
    /// <summary>
    /// 退签
    /// </summary>
    [Description("退签")]
    ReturnSigned = 4,
    /// <summary>
    /// 同城派送中
    /// </summary>
    [Description("同城派送中")]
    LocalDelivering = 5,
    /// <summary>
    /// 退回
    /// </summary>
    [Description("退回")]
    ReturnBack = 6,
    /// <summary>
    /// 转投
    /// </summary>
    [Description("转投")]
    Redirect = 7
}
