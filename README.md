# ExpressTrack - 快递物流查询服务

一个基于 .NET 8 的快递物流查询服务 API，支持顺丰、圆通、韵达、中通、申通、极兔、德邦等多家快递公司物流信息查询。

## 功能特性

- 支持多家主流快递公司
- 单条和批量快递查询
- RESTful API 设计
- Swagger 文档支持

## 支持的快递公司

| 快递公司 | 说明 |
|---------|------|
| 顺丰 (SF) | 顺丰开放平台 |
| 中通 (ZTO) | 中通开放平台 |
| 韵达 (YD) | 韵达开放平台 |
| 申通 (STO) | 申通开放平台 |
| 极兔 (JT) | 极兔开放平台 |
| 德邦 (DBL) | 德邦开放平台 |

## 项目结构

```
ExpressTrack_Demo/
├── ExpressTrack/                    # 核心类库
│   ├── Configuration/               # 配置类
│   │   └── ExpressSettings.cs      # 快递平台配置
│   ├── Models/                     # 数据模型
│   │   ├── ApiModels.cs           # API模型
│   │   ├── DTOs.cs                # 数据传输对象
│   │   └── Enums.cs               # 枚举定义
│   ├── Services/                   # 服务层
│   │   └── ExpressTrackService.cs # 快递查询服务
│   └── Extensions/                 # 扩展方法
│       └── StringExtensions.cs
├── ExpressTrack.App/               # Web API 项目
│   ├── Controllers/               # 控制器
│   │   └── ExpressTrackController.cs
│   ├── Program.cs                  # 程序入口
│   └── appsettings.json           # 配置文件
└── ExpressTrack.slnx               # 解决方案文件
```

## 快速开始

### 前置要求

- .NET 8 SDK
- 各快递公司开放平台账号

### 1. 配置快递平台密钥

在使用本项目之前，您需要注册并获取各快递公司开放平台的 API 密钥。

**各平台开放平台地址：**

- 顺丰：https://open.sf-express.com/
- 中通：https://open.zto.com/
- 韵达：https://open.yundaex.com/
- 申通：https://open.sto.cn/
- 极兔：https://open.jtexpress.com.cn/
- 德邦：https://dpopen.deppon.com/

**配置方式：**

编辑 `ExpressTrack/Configuration/ExpressSettings.cs` 文件中的 `Default` 属性，将占位符替换为您的实际密钥：

```csharp
SF = new SFConfig
{
    PartnerId = "您的PartnerId",
    Secret = "您的Secret密钥",
    ServiceCode = "EXP_RECE_SEARCH_ROUTES"
},
```

### 2. 运行项目

```bash
cd ExpressTrack.App
dotnet run
```

服务启动后，访问 http://localhost:5094/swagger 查看 API 文档。

## API 接口

### 查询快递物流

**POST** `/api/ExpressTrack/track`

请求体：
```json
{
  "expressNo": "SF12345678901",
  "phoneNumber": "1234"
}
```

响应：
```json
{
  "success": true,
  "message": "查询成功",
  "data": {
    "expressNo": "SF1234567890",
    "expressCompany": "顺丰速运",
    "status": "在途中",
    "traces": [
      {
        "time": "2024-01-01 10:00:00",
        "content": "快件已发出",
        "location": "深圳"
      }
    ]
  }
}
```

### 批量查询

**POST** `/api/ExpressTrack/track/batch`

请求体：
```json
[
    {
      "expressNo": "SF12345678901",
      "phoneNumber": "1234"
    },
    {
      "expressNo": "SF12345678902",
      "phoneNumber": "2345"
    },
]
```

## 配置说明

### 监听地址

默认监听地址为 `http://127.0.0.1:5000`，可在 `appsettings.json` 中配置 `Urls` 参数，或通过环境变量 `Urls` 设置。

### 日志配置

日志级别可在 `appsettings.json` 中配置，默认级别为 `Information`。

## 开发说明

### 添加新的快递公司

1. 在 `ExpressTrack/Models/Enums.cs` 中添加快递公司枚举
2. 在 `ExpressTrack/Configuration/ExpressSettings.cs` 中添加配置类
3. 在 `ExpressTrack/Services/ExpressTrackService.cs` 中实现查询逻辑

## 许可证

本项目采用 MIT 许可证。

## 免责声明

本项目仅供学习交流使用。使用者需自行注册各快递公司开放平台账号，并遵守其服务条款。如有任何问题，请联系相关快递公司。
