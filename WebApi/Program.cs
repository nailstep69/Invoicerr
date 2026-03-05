using Microsoft.EntityFrameworkCore;
using DataAccess;
using DataAccess.Extensions;
using BusinessLogic.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DataAccess.AppContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddRepositories();
builder.Services.AddServices();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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