namespace LiveHU.Services;

public class CaptureService
{
    public bool IsCapturing { get; private set; }

    public void StartCapture()
    {
        IsCapturing = true;
    }

    public void StopCapture()
    {
        IsCapturing = false;
    }
}