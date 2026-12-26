namespace SerialMonitor.Blazor;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage())
        {
            Title = "Serial monitor",
            Width = 1280,
            Height = 760,
            MinimumWidth = 920,
            MinimumHeight = 600,
        };
}
