namespace WebviewControlBug;
public partial class MainComponent(IPopUp pop)
{
    private async Task OpenAsync()
    {
        //this pretends like i need it.
        pop.ClosedAsync = CloseAsync;
        await pop.LoadAsync("Test", "This is a test");
    }
    private async Task CloseAsync()
    {
        pop.ClosedAsync = null;
    }
}