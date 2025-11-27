using Amazon;
using Amazon.S3;
using DzAWS.Context;
using DzAWS.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<FileContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Default");
    options.UseNpgsql(connectionString);
});

builder.Services.AddSingleton<IAmazonS3>((serviceProvider) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<S3Options>>().Value;
    var config = new AmazonS3Config()
    {
        RegionEndpoint = RegionEndpoint.GetBySystemName(options.Region),
    };
    
    return new AmazonS3Client(config);
});

builder.Services.AddOptions<S3Options>().Configure(options =>
{
    options.Region = "eu-north-1";
    options.Bucket = "unictajitel-bucket";
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();