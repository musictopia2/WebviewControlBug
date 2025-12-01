namespace WebviewControlBug;
/// <summary>
/// Interaction logic for SampleWindow.xaml
/// </summary>
public partial class SampleWindow : Window
{
    public SampleWindow(string title)
    {
        Resources.Add("services", StartUp.GetProvider());
        InitializeComponent();
        Topmost = true;
        ResizeMode = ResizeMode.NoResize;
        WindowStyle = WindowStyle.None;
        Title = title;
    }
}