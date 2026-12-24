using PhanurWeb.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 获取数据库连接字符串
var connectionString = builder.Configuration
    .GetConnectionString("PhanurWebDb")
    ?? throw new InvalidOperationException(
        "未配置数据库连接字符串"
    );

// 注册 PostgreSQL 数据源
builder.Services.AddNpgsqlDataSource(connectionString);

// 注册数据访问组件
builder.Services.AddScoped<BlogRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/posts/", () =>
{
    return Results.File(
        Path.Combine(
            app.Environment.WebRootPath,
            "posts.html"
        ),
        "text/html; charset=utf-8"
    );
});

app.MapGet("/posts/page/{page:int}/", () =>
{
    return Results.File(
        Path.Combine(
            app.Environment.WebRootPath,
            "posts.html"
        ),
        "text/html; charset=utf-8"
    );
});

app.MapGet("/posts/{slug}/", () =>
{
    return Results.File(
        Path.Combine(
            app.Environment.WebRootPath,
            "post.html"
        ),
        "text/html; charset=utf-8"
    );
});

app.Run();
