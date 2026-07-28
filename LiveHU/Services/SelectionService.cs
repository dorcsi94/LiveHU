using LiveHU.Helpers;
using LiveHU.Models;
using LiveHU.Views;
using Microsoft.UI.Xaml;
using System;

namespace LiveHU.Services;

public sealed class SelectionService
{
    private SelectionWindow? _selectionWindow;

    public void Show()
    {
        if (_selectionWindow is not null)
        {
            _selectionWindow.AppWindow.Show();
            _selectionWindow.Activate();
            return;
        }

        _selectionWindow = new SelectionWindow();
        _selectionWindow.Closed += SelectionWindow_Closed;
        _selectionWindow.Activate();
    }

    public SelectionRegion GetRegion()
    {
        if (_selectionWindow is null)
        {
            throw new InvalidOperationException("Előbb nyisd meg és helyezd el a kijelölőkeretet.");
        }

        WindowHelper.Rect bounds = WindowHelper.GetBounds(_selectionWindow);

        return new SelectionRegion
        {
            X = bounds.Left,
            Y = bounds.Top,
            Width = bounds.Width,
            Height = bounds.Height
        };
    }

    public void Hide()
    {
        _selectionWindow?.AppWindow.Hide();
    }

    public void ShowExisting()
    {
        _selectionWindow?.AppWindow.Show();
    }

    private void SelectionWindow_Closed(object sender, WindowEventArgs args)
    {
        _selectionWindow = null;
    }
}
