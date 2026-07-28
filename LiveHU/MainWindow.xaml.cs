using LiveHU.Services;
using Microsoft.UI.Xaml;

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

    private void TestCaptureButton_Click(object sender, RoutedEventArgs e)
    {
        if (_captureService.IsCapturing)
        {
            _captureService.StopCapture();
            TestCaptureButton.Content = "Capture teszt";
        }
        else
        {
            _captureService.StartCapture();
            TestCaptureButton.Content = "Capture leállítása";
        }
    }
}