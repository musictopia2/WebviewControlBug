namespace WebviewControlBug;
public static class StartUp
{
    public static Action? CloseOut { get; set; }
    private readonly static ServiceCollection _services = new();
    private static ServiceProvider? _provides;
    public static Action<ServiceCollection>? ExtraServiceProcesses { get; set; }
    private static bool _loaded = false;
    public static ServiceProvider GetProvider()
    {
        if (_loaded)
        {
            return _provides!;
        }
        _services.AddWpfBlazorWebView();
        _services.AddBlazorWebViewDeveloperTools();
        _services.RegisterWPFServices();
        _services.RegisterBlazorBeginningClasses();
        _services.AddSingleton<IPopUp, BasicPopup>();
        _loaded = true;
        _provides = _services.BuildServiceProvider();
        return _provides;
    }
    public static IServiceCollection TransferPopups(this IServiceCollection services)
    {
        var provider = GetProvider();
        IPopUp pop = provider.GetRequiredService<IPopUp>();
        services.AddSingleton(pop);
        return services;
    }
}