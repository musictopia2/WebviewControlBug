namespace WebviewControlBug;
public interface IPopUp
{
    Func<Task>? ClosedAsync { get; set; }
    Task LoadAsync(string title, string message);
}