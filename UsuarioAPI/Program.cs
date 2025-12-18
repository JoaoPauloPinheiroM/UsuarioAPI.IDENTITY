using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UsuarioAPI.Authorization;
using UsuarioAPI.Data;
using UsuarioAPI.Models;
using UsuarioAPI.Services;

var builder = WebApplication.CreateBuilder(args);



//eu adicionei um secrets key no projeto com o nome SymmetricSecurityKey -> onde eu acesso com _configuration entre colchetes: ["SymmetricSecurityKey"]
// para iniciar o secrets eu usei o comando: dotnet user-secrets init e para adicionar o secrets eu usei o comando: dotnet user-secrets set "SymmetricSecurityKey" "minha-chave"
var connectionString = builder.Configuration["ConnectionStrings:UsuarioConnection"];

builder.Services.AddDbContext<UsuarioDbContext>(
    options =>
    {
        options.UseMySql(connectionString , ServerVersion.AutoDetect(connectionString));
    });

builder.Services.AddIdentity<Usuario, IdentityRole>()
    .AddEntityFrameworkStores<UsuarioDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication( options => { 
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration ["SymmetricSecurityKey"])),
        ValidateAudience = false,
        ValidateIssuer = false,
        ClockSkew = TimeSpan.Zero
    };
}
);

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddSingleton<IAuthorizationHandler , IdadeAuthorization>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("IdadeMinima", policy =>
            policy.AddRequirements(new IdadeMinima(18))
    );
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
// Configuração do Swagger para aceitar JWT
builder.Services.AddSwaggerGen(c =>
{
    // 1. Definição: Cria o botão "Authorize" na interface do Swagger
    c.AddSecurityDefinition("Bearer" , new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization" ,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey ,
        Scheme = "Bearer" ,
        BearerFormat = "JWT" ,
        In = Microsoft.OpenApi.Models.ParameterLocation.Header ,
        Description = "Insira o token JWT desta maneira: Bearer {seu token}"
    });

    // 2. Requisito: Aplica a segurança globalmente (coloca o cadeado nas rotas)
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
