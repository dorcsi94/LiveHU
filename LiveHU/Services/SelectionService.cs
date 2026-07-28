using LiveHU.Views;
using Microsoft.UI.Xaml;

namespace LiveHU.Services;

public class SelectionService
{
    private SelectionWindow? _selectionWindow;

    public void Show()
    {
        if (_selectionWindow is not null)
        {
            _selectionWindow.Activate();
            return;
        }

        _selectionWindow = new SelectionWindow();
        _selectionWindow.Closed += SelectionWindow_Closed;
        _selectionWindow.Activate();
    }

    private void SelectionWindow_Closed(object sender, WindowEventArgs args)
    {
        _selectionWindow = null;
    }
}