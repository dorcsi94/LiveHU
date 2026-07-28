using LiveHU.Views;
using Microsoft.UI.Xaml;

namespace LiveHU.Services;

public class OverlayService
{
    private OverlayWindow? _overlayWindow;

    public void Show()
    {
        if (_overlayWindow is not null)
        {
            _overlayWindow.Activate();
            return;
        }

        _overlayWindow = new OverlayWindow();
        _overlayWindow.Closed += OverlayWindow_Closed;
        _overlayWindow.Activate();
    }

    private void OverlayWindow_Closed(object sender, WindowEventArgs args)
    {
        _overlayWindow = null;
    }
}