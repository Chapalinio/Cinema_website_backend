using BLL.MapperProfile;
using BLL.Services;
using DLL.Context;
using DLL.Repositories;
using DLL.Repositories.Interfaces;
using Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UI.MapperProfile;
using UI.Validators.Comment;
using UI.Validators.Film;
using UI.Validators.FilmSession;
using UI.Validators.User;

namespace homework10WEB_API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowSpecificOrigin", policy =>
            {
                policy.WithOrigins("http://localhost:4200") // here change on your front-end url
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("def")));

        builder.Services.AddIdentityCore<User>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 6;

            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_.-";

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 3;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
        }).AddRoles<IdentityRole>().AddEntityFrameworkStores<AppDbContext>().AddSignInManager();

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["JWT:issuer"],
                ValidAudience = builder.Configuration["JWT:audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:key"])),
                RoleClaimType = ClaimTypes.Role,
                ClockSkew = TimeSpan.Zero,

                NameClaimType = JwtRegisteredClaimNames.UniqueName,

            };
        });

        builder.Services.AddAuthorization();

        builder.Services.AddTransient<AuthService>();
        builder.Services.AddTransient<JwtTokenService>();
        builder.Services.AddTransient<RolesSeederService>();
        builder.Services.AddTransient<UserAccountService>();

        builder.Services.AddTransient<IFilmSuggestionRepository, FilmSuggestionRepository>();
        builder.Services.AddTransient<FilmSuggestionService>();

        builder.Services.AddTransient<IFilmSessionRepository, FilmSessionRepository>();
        builder.Services.AddTransient<FilmSessionService>();

        builder.Services.AddTransient<IFilmRepository, FilmRepository>();
        builder.Services.AddTransient<FilmService>();

        builder.Services.AddTransient<IRepository<Comment>, CommentRepository>();
        builder.Services.AddTransient<CommentService>();

        builder.Services.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();

        builder.Services.AddValidatorsFromAssemblyContaining<FilmCreateRequestValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<FilmUpdateRequestValidator>();

        builder.Services.AddValidatorsFromAssemblyContaining<FilmSessionCreateRequestValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<FilmSessionUpdateRequestValidator>();

        builder.Services.AddValidatorsFromAssemblyContaining<UserRegisterRequestValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<UserLoginRequestValidator>();

        builder.Services.AddValidatorsFromAssemblyContaining<CommentCreateValidator>();

        builder.Services.AddAutoMapper(opt =>
        {
            opt.AddProfile<ReqResToDtoProfile>();
            opt.AddProfile<DtoToEntityProfile>();
        });

        builder.Services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                In = ParameterLocation.Header,
                Description = "Please enter a valid token",
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "Bearer"
            });

            c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
            });
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseCors("AllowSpecificOrigin");

        app.UseAuthentication();
        app.UseAuthorization();

        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var seeder = services.GetRequiredService<RolesSeederService>();
            await seeder.SeedRolesAsync();
        }

        app.MapControllers();

        app.Run();
    }
}
