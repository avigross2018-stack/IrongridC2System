using AssetsApi.Data;
using AssetsApi.Repos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString =
builder.Configuration.GetConnectionString("MySql");
builder.Services.AddDbContext<AssetDbContext>(option => 
    option.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IAssetRepo, AssetRepo>();
// builder.Services.AddScoped<IMemberRepo, MemberRepo>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();