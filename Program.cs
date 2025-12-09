using HotelBookingSystem;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Serilog; 
using Microsoft.Extensions.Configuration; 


try
{
    // 3. КОНФИГУРАЦИЯ СЕРВЕРА ЛОГИРОВАНИЯ (Serilog)
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build())
        .Enrich.FromLogContext()
        // Настройка вывода в консоль (с миллисекундами)
        .WriteTo.Console(
            outputTemplate: "{Timestamp:HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        )
        // 🔑 4. НАСТРОЙКА ОТПРАВКИ ЛОГОВ В SEQ
        .WriteTo.Seq("http://localhost:5341")
        .CreateLogger();

    // Запускаем логгирование сразу после создания логгера
    Log.Information("Запуск веб-хоста...");

    var builder = WebApplication.CreateBuilder(args);


    builder.Host.UseSerilog();



    // Add services to the container.
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();

    // РЕГИСТРАЦИЯ СЕРВИСА ДЛЯ ХЕШИРОВАНИЯ ПАРОЛЕЙ
    builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

    builder.Services.AddAuthentication("CookieAuth")
        .AddCookie("CookieAuth", options =>
        {
            options.LoginPath = "/Auth/Login";
            options.LogoutPath = "/Auth/Logout";
            options.AccessDeniedPath = "/Home/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromDays(7);
        });


    // настройка локализации
    builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

    builder.Services.AddControllersWithViews()
        .AddViewLocalization()
        .AddDataAnnotationsLocalization(options => {
            options.DataAnnotationLocalizerProvider = (type, factory) =>
                factory.Create(typeof(SharedValidationResource));
        });

    var app = builder.Build();

    // === ИСПРАВЛЕННЫЙ ВЫЗОВ ИНИЦИАЛИЗАТОРА ДАННЫХ ===
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var passwordHasher = services.GetRequiredService<IPasswordHasher<User>>();
            await DbInitializer.InitializeAsync(context, passwordHasher);
        }
        catch (Exception ex)
        {
            // 🔑 Используем Serilog для записи ошибки инициализации
            Log.Error(ex, "Произошла ошибка при инициализации администратора.");
        }
    }


    // настройка языков с cookie провайдером
    var supportedCultures = new[]
    {
        new CultureInfo("ru"),
        new CultureInfo("en"),
        new CultureInfo("kk")
    };

    var localizationOptions = new RequestLocalizationOptions()
    {
        DefaultRequestCulture = new RequestCulture("ru"),
        SupportedCultures = supportedCultures,
        SupportedUICultures = supportedCultures,
        RequestCultureProviders = new List<IRequestCultureProvider>
        {
            new CookieRequestCultureProvider()
        }
    };

    app.UseRequestLocalization(localizationOptions);


    if (app.Environment.IsDevelopment())
    {
        app.UseMigrationsEndPoint();
    }
    else
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseSerilogRequestLogging();

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    // Authentication middleware
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    // Отлавливаем критические ошибки, которые возникают до запуска хоста
    Log.Fatal(ex, "Хост приложения неожиданно завершил работу.");
}
finally
{
    // Гарантируем, что все логи, находящиеся в буфере, будут отправлены в Seq
    Log.CloseAndFlush();
}