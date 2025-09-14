// Chinese comments
var builder = WebApplication.CreateBuilder(args);

// 将控制器服务添加到容器中
builder.Services.AddControllers();

var app = builder.Build();

// 配置HTTP请求管道
app.UseAuthorization();

app.MapControllers();

app.Run();
