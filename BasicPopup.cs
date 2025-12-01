namespace WebviewControlBug;
public class BasicPopup : IPopUp
{
    public Func<Task>? ClosedAsync { get; set; }
    private SampleWindow? _window;
    public BasicPopup()
    {
        StartUp.CloseOut = Close;
    }
    public Task LoadAsync(string title, string message)
    {
        _window = new(title);
        _window.Show();
        return Task.CompletedTask;
    }
    private void Close()
    {
        _window?.Close(); //only if not null.
    }
}