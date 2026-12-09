using System.Reflection;
using System.Windows;

namespace DPrintSpoolerManager;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();

        Version? version = Assembly.GetExecutingAssembly().GetName().Version;
        VersionText.Text = $"Version {version?.ToString(3) ?? "Unknown"}";
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
