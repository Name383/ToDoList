using Microsoft.Extensions.Logging;

namespace ToDoList
{
    ///класс для настройки и создания мауи приложения
    public static class MauiProgram
    {
        ///создает и настраивает мауи приложение
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                //настройка шрифтов приложения
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            //добавление логирования в режиме отладки
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
