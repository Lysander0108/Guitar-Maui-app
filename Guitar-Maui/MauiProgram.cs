using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging;
using Guitar_Maui.Model;
using Guitar_Maui.Model.Services;

namespace Guitar_Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "guitar.db");
        
        //db reg
        builder.Services.AddDbContextFactory<dbContext>(options =>
            options.UseSqlite($"Filename={dbPath}"));

        //model reg
        builder.Services.AddSingleton<LessonService>();
        builder.Services.AddSingleton<UserService>();
        builder.Services.AddSingleton<CourseService>();
        builder.Services.AddTransient<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}