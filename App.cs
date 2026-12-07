namespace Kadry;

public class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage()) { Title = "Кадри науковців" };
}
