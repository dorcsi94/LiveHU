using LiveHU.Services;
using Microsoft.UI.Xaml;
using System;
using System.IO;
using System.Threading.Tasks;

namespace LiveHU;

public sealed partial class MainWindow : Window
{
    private readonly OverlayService _overlayService = new();
    private readonly SelectionService _selectionService = new();
    private readonly CaptureService _captureService = new();

    public MainWindow()
    {
        InitializeComponent();

        OpenOverlayButton.Click += OpenOverlayButton_Click;
        OpenSelectionButton.Click += OpenSelectionButton_Click;
        TestCaptureButton.Click += TestCaptureButton_Click;
    }

    private void OpenOverlayButton_Click(object sender, RoutedEventArgs e)
    {
        _overlayService.Show();
    }

    private void OpenSelectionButton_Click(object sender, RoutedEventArgs e)
    {
        _selectionService.Show();
    }

    private async void TestCaptureButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            TestCaptureButton.IsEnabled = false;
            CaptureStatusTextBlock.Text = "Képernyőkép készítése…";

            var region = _selectionService.GetRegion();
            _selectionService.Hide();

            await Task.Delay(150);

            string outputPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                "LiveHU",
                "capture.png");

            string savedPath = await _captureService.CaptureAsync(region, outputPath);
            CaptureStatusTextBlock.Text = $"Képernyőkép elkészült: {savedPath}";
        }
        catch (Exception exception)
        {
            CaptureStatusTextBlock.Text = $"Hiba: {exception.Message}";
        }
        finally
        {
            _selectionService.ShowExisting();
            TestCaptureButton.IsEnabled = true;
        }
    }
}
