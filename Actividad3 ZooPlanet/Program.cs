    using Actividad3_ZooPlanet.Models.Entities;
    using Actividad3_Zooplanet.Repositories;
    using Actividad3_Zooplanet.Services;
    using Microsoft.EntityFrameworkCore;

    var builder = WebApplication.CreateBuilder(args);

    // ✅ Registrar MVC
    builder.Services.AddControllersWithViews();

    // ✅ Registrar DbContext con cadena de conexión MySQL
    builder.Services.AddDbContext<AnimalesContext>(options =>
        options.UseMySql(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            new MySqlServerVersion(new Version(5, 7, 18))
        )
    );

    // ✅ Registrar repositorios concretos para Clase y Especies
    builder.Services.AddScoped<Repository<Clase>>(sp =>
        new Repository<Clase>(sp.GetRequiredService<AnimalesContext>())
    );

    builder.Services.AddScoped<Repository<Especies>>(sp =>
        new Repository<Especies>(sp.GetRequiredService<AnimalesContext>())
    );

    // ✅ Registrar ClasesService
    builder.Services.AddScoped<ClasesService>();

    var app = builder.Build();

    // ✅ Habilitar archivos estáticos antes del ruteo
    app.UseStaticFiles();

    // ✅ Habilitar enrutamiento
    app.UseRouting();

    // ✅ Rutas de áreas primero (muy importante)
    app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );

    // ✅ Luego la ruta por defecto
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}"
    );

    app.Run();
