using Microsoft.Maui.LifecycleEvents;

namespace Kadry;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() =>
        MauiApp.CreateBuilder()
            .UseMauiApp<App>()
            // Підтвердження при закритті вікна (хрестик або Alt+F4)
            .ConfigureLifecycleEvents(events => events.AddWindows(windows => windows.OnWindowCreated(window =>
                window.AppWindow.Closing += async (_, args) =>
                {
                    args.Cancel = true;
                    var page = Application.Current!.Windows[0].Page!;
                    if (await page.DisplayAlertAsync("Вихід",
                            "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні"))
                        Application.Current.Quit();
                })))
            .Build();
}
