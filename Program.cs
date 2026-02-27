using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Task_Board_Api.Data;
using Task_Board_Api.Repository;
using Task_Board_Api.Service;

var builder = WebApplication.CreateBuilder(args);
var key = "THIS_IS_MY_SUPER_SECRET_KEY_123456";

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

//Inject DI from Repo
builder.Services.AddScoped<ITaskRpository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<ITokenService, TokenService>();

//Inject DI from DB
builder.Services.AddDbContext<ApplicationDbContext>(options=>options.UseSqlServer
(builder.Configuration.GetConnectionString("DefaultConnection")));

//Adding jwt into our project
builder.Services.AddAuthentication(options=>
{
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime =true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:key"]))
    };
});




var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();


//Enable Middleware to integrate swagger Json documentation
app.UseSwagger();

//Enable Swagger UI for interactive API testing (used in dev)
app.UseSwaggerUI();

//Redirect all HTTP Requests to HTTPS for Security
app.UseHttpsRedirection();

//Map attribute routed controllers to endpoints
app.MapControllers();



//Start the application and begin listening for incoming requests
app.Run();

