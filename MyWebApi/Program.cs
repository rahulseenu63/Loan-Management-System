using Microsoft.EntityFrameworkCore;
using MyWebApi.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//  Add Controllers
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

//  Add Swagger (Optional but Recommended)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//  Add DbContext (MySQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("constr"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("constr")
        )
    ));

var app = builder.Build();

//  Configure Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();   //  Important for Controller APIs

app.Run();