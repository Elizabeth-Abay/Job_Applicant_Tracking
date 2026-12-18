using Microsoft.AspNetCore.Identity;

using IBT_BE_Proj.Utils;

using IBT_BE_Proj.Controller;

using IBT_BE_Proj.Service;

using IBT_BE_Proj.Entity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IPasswordHasher<UserAuthEntity>, PasswordHasher<UserAuthEntity>>();
builder.Services.AddSingleton<HashUtilInterface , HashUtil>();
builder.Services.AddScoped<AuthServiceInterface, AuthService>();
builder.Services.AddScoped<TokenServiceInterface, TokenService>();
builder.Services.AddOptions<JwtOptions>().BindConfiguration(JwtOptions.SectionName).Validate(o => !string.IsNullOrWhiteSpace(o.SigningKey), "JwtOptions:SigningKey is required.").ValidateOnStart();
// registering the options - ie the configuration files for token service
// and binding means getting the "JwtOptions" prop from appsettings.json and use the props
// from there to create the options object and validation - make sure the SigningKey prop is string and not null

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.MapGet("/api/v1", () => Results.Ok(new { status = "ok", timestamp = DateTime.UtcNow }));

app.UseAuthorization();

app.MapControllers();

app.Run();
