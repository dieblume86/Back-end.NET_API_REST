using Dot.Net.WebApi.Data;
using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Profiles;
using Dot.Net.WebApi.Models.Services;
using Dot.Net.WebApi.Models.Services.Interfaces;
using Dot.Net.WebApi.Repositories;
using Dot.Net.WebApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LocalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<User, IdentityRole>().AddEntityFrameworkStores<LocalDbContext>();

builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IUserService, UserService>();

builder.Services.AddTransient<IBidListRepository, BidListRepository>();
builder.Services.AddTransient<IBidListService, BidListService>();

builder.Services.AddTransient<ICurvePointRepository, CurvePointRepository>();
builder.Services.AddTransient<ICurvePointService, CurvePointService>();

builder.Services.AddTransient<IRatingRepository, RatingRepository>();
builder.Services.AddTransient<IRatingService, RatingService>();

builder.Services.AddTransient<IRuleNameRepository, RuleNameRepository>();
builder.Services.AddTransient<IRuleNameService, RuleNameService>();

builder.Services.AddTransient<ITradeRepository, TradeRepository>();
builder.Services.AddTransient<ITradeService, TradeService>();


builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<UserProfile>();
    cfg.AddProfile<BidListProfile>();
    cfg.AddProfile<CurvePointProfile>();
    cfg.AddProfile<RatingProfile>();
    cfg.AddProfile<RuleNameProfile>();
    cfg.AddProfile<TradeProfile>();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles =
    [
        "Admin",
        "Trader",
        "User"
    ];

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

app.Run();
