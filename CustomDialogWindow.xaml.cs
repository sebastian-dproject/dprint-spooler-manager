using System.Windows;
using System.Windows.Media;
using System.Windows.Input;

namespace DPrintSpoolerManager;

public enum AppDialogKind
{
    Information,
    Warning,
    Error,
    Confirmation
}

public partial class CustomDialogWindow : Window
{
    private bool _confirmed;

    private CustomDialogWindow(
        string title,
        string message,
        AppDialogKind kind,
        bool showCancel,
        string confirmText)
    {
        InitializeComponent();

        Title = title;
        DialogTitle.Text = title;
        DialogMessage.Text = message;
        ConfirmButton.Content = confirmText;
        CancelButton.Visibility = showCancel ? Visibility.Visible : Visibility.Collapsed;
        CancelButton.IsCancel = showCancel;

        switch (kind)
        {
            case AppDialogKind.Warning:
                IconText.Text = "!";
                IconText.Foreground = Brush("StatusWorking");
                IconBadge.Background = Brush("DangerBackground");
                ConfirmButton.Background = Brush("DangerBackground");
                ConfirmButton.Foreground = Brush("DangerForeground");
                break;
            case AppDialogKind.Error:
                IconText.Text = "×";
                IconText.Foreground = Brush("StatusError");
                IconBadge.Background = Brush("DangerBackground");
                break;
            case AppDialogKind.Information:
                IconText.Text = "i";
                IconText.Foreground = Brush("Accent");
                break;
            default:
                IconText.Text = "?";
                IconText.Foreground = Brush("Accent");
                break;
        }
    }

    public static bool Show(
        Window owner,
        string title,
        string message,
        AppDialogKind kind = AppDialogKind.Information,
        bool showCancel = false,
        string confirmText = "OK")
    {
        var dialog = new CustomDialogWindow(
            title, message, kind, showCancel, confirmText)
        {
            Owner = owner
        };

        dialog.ShowDialog();
        return dialog._confirmed;
    }

    private static Brush Brush(string key) =>
        (Brush)Application.Current.FindResource(key);

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        _confirmed = true;
        DialogResult = true;
    }
}
