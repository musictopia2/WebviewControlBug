namespace WebviewControlBug;
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        Resources.Add("services", StartUp.GetProvider());
        Start.DoTab = tt1.StartTabProcesses;
        InitializeComponent();
    }
}