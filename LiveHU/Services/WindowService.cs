using LiveHU.Models;

namespace LiveHU.Services;

public class WindowService
{
    private readonly SelectionRegion _region = new();

    public SelectionRegion Region => _region;

    public void SetRegion(int x, int y, int width, int height)
    {
        _region.X = x;
        _region.Y = y;
        _region.Width = width;
        _region.Height = height;
    }

    public void SetPosition(int x, int y)
    {
        _region.X = x;
        _region.Y = y;
    }

    public void SetSize(int width, int height)
    {
        _region.Width = width;
        _region.Height = height;
    }

    public int X => _region.X;
    public int Y => _region.Y;
    public int Width => _region.Width;
    public int Height => _region.Height;
}