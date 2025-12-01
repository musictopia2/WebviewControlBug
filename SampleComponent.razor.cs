namespace WebviewControlBug;
public partial class SampleComponent(IPopUp pop)
{
    private async Task CloseAsync()
    {
        StartUp.CloseOut?.Invoke();
        await pop.ClosedAsync.InvokeAsync();
    }
}