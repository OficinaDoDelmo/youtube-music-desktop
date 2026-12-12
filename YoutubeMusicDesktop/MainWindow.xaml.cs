using System.Diagnostics;
using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace YoutubeMusicDesktop;

public partial class MainWindow : Window
{
    private const string MusicUrl = "https://music.youtube.com/";

    public MainWindow()
    {
        InitializeComponent();
        Loaded += InitializeBrowserAsync;
    }

    private async void InitializeBrowserAsync(object sender, RoutedEventArgs e)
    {
        try
        {
            var profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YouTubeMusicDesktop", "WebView2");
            Directory.CreateDirectory(profile);
            var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: profile);
            await MusicView.EnsureCoreWebView2Async(environment);
            MusicView.CoreWebView2.Settings.IsStatusBarEnabled = false;
            MusicView.CoreWebView2.Settings.AreDevToolsEnabled = false;
            MusicView.CoreWebView2.Settings.IsZoomControlEnabled = true;
            MusicView.CoreWebView2.NewWindowRequested += (_, args) =>
            {
                // Keep YouTube Music navigation and sign-in flows inside the app.
                args.Handled = true;
                MusicView.CoreWebView2.Navigate(args.Uri);
            };
            MusicView.CoreWebView2.NavigationStarting += (_, _) =>
            {
                ErrorPanel.Visibility = Visibility.Collapsed;
                LoadingPanel.Visibility = Visibility.Visible;
            };
            MusicView.CoreWebView2.NavigationCompleted += (_, args) =>
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
                ErrorPanel.Visibility = args.IsSuccess ? Visibility.Collapsed : Visibility.Visible;
            };
            MusicView.CoreWebView2.Navigate(MusicUrl);
        }
        catch (Exception ex)
        {
            LoadingPanel.Visibility = Visibility.Collapsed;
            MessageBox.Show(this,
                "Não foi possível iniciar o navegador integrado. Instale/atualize o Microsoft Edge WebView2 Runtime e tente novamente.\n\n" + ex.Message,
                "YouTube Music Desktop", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Back_Click(object sender, RoutedEventArgs e) { if (MusicView.CoreWebView2?.CanGoBack == true) MusicView.CoreWebView2.GoBack(); }
    private void Forward_Click(object sender, RoutedEventArgs e) { if (MusicView.CoreWebView2?.CanGoForward == true) MusicView.CoreWebView2.GoForward(); }
    private void Reload_Click(object sender, RoutedEventArgs e) => MusicView.CoreWebView2?.Reload();
    private void Retry_Click(object sender, RoutedEventArgs e)
    {
        ErrorPanel.Visibility = Visibility.Collapsed;
        LoadingPanel.Visibility = Visibility.Visible;
        MusicView.CoreWebView2?.Navigate(MusicUrl);
    }
    private void OpenBrowser_Click(object sender, RoutedEventArgs e) => Process.Start(new ProcessStartInfo(MusicUrl) { UseShellExecute = true });
}
