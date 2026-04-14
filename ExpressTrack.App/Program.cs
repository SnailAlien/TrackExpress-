using ExpressTrack.Configuration;
using ExpressTrack.Services;

var builder = WebApplication.CreateBuilder(args);

// 注册快递配置
builder.Services.AddSingleton(ExpressSettings.Default);

// 注册服务
builder.Services.AddScoped<ExpressTrackService>();

// 添加控制器
builder.Services.AddControllers();

// 添加Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "快递物流查询服务 API",
        Version = "v1",
        Description = "支持顺丰、圆通、韵达、中通、申通、极兔、德邦等多家快递公司物流查询"
    });
});

// 配置日志
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// 获取监听地址
var urls = builder.Configuration["Urls"] ?? "http://127.0.0.1:5000";

// 在构建前设置监听地址（必须在Build之前调用）
builder.WebHost.UseUrls(urls);

var app = builder.Build();

// 配置管道
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();

app.Run();
