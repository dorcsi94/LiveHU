using LiveHU.Helpers;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using System;
using WinRT.Interop;

namespace LiveHU.Views;

public sealed partial class SelectionWindow : Window
{
    public SelectionWindow()
    {
        InitializeComponent();

        Activated += SelectionWindow_Activated;
    }

    private void SelectionWindow_Activated(object sender, WindowActivatedEventArgs e)
    {
        Activated -= SelectionWindow_Activated;

        WindowHelper.SetAlwaysOnTop(this);

        IntPtr hwnd = WindowNative.GetWindowHandle(this);
        WindowId id = Win32Interop.GetWindowIdFromWindow(hwnd);
        AppWindow appWindow = AppWindow.GetFromWindowId(id);

        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.SetBorderAndTitleBar(false, false);
        }
    }
}