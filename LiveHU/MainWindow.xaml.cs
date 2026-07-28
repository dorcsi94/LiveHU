using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using LiveHU.Views;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace LiveHU
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private OverlayWindow? _overlayWindow;

        public MainWindow()
        {
            InitializeComponent();
            OpenOverlayButton.Click += OpenOverlayButton_Click;
        }

        private void OpenOverlayButton_Click(object? sender, RoutedEventArgs e)
        {
            if (_overlayWindow != null)
            {
                // Bring existing overlay to front
                _overlayWindow.Activate();
                return;
            }

            // Create a new overlay and show it
            _overlayWindow = new OverlayWindow();
            // When the overlay is closed, clear the reference so a new one can be created later
            _overlayWindow.Closed += OverlayWindow_Closed;
            _overlayWindow.Activate();
        }

        private void OverlayWindow_Closed(object? sender, object? e)
        {
            _overlayWindow = null;
        }
    }
}
