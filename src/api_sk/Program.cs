using api_sk.Middleware;
using Microsoft.AspNetCore.ResponseCompression;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

/*Swagger UI*/
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/*Added services to DI*/
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserDal, UserDal>();

/*AutoMapper*/
builder.Services.AddAutoMapper(m => m.AddProfile<UserMapper>());

/*Response Compression*/
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});

/*Health Checks*/
builder.Services.AddHealthChecks();

var app = builder.Build();

/*Custom Middleware*/
app.UseMiddleware<AuthenticationMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

/*Use Response Compression*/
app.UseResponseCompression();

/*Health Checks*/
app.MapHealthChecks("/health");

app.Run();
