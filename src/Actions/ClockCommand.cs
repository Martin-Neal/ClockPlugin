namespace Loupedeck.ClockPlugin;

using System;

public class ClockCommand : PluginDynamicCommand
{
    private Timer? _timer;
    private String _lastTime = String.Empty;

    public ClockCommand()
        : base(displayName: "Clock", description: "Displays the current time", groupName: "System")
    {
    }

    protected override Boolean OnLoad()
    {
        _timer = new Timer(_ => this.UpdateClock(), null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
        return true;
    }

    protected override Boolean OnUnload()
    {
        _timer?.Dispose();
        _timer = null;

        return true;
    }

    private void UpdateClock()
    {
        var time = DateTime.Now.ToString("HH:mm");

        if (_lastTime != time)
        {
            _lastTime = time;
            ActionImageChanged();
        }
    }

    protected override BitmapImage GetCommandImage(String actionParameter, PluginImageSize imageSize)
    {
        using var builder = new BitmapBuilder(imageSize);

        builder.DrawText(DateTime.Now.ToString("HH:mm"), fontSize: 50);

        return builder.ToImage();
    }

    protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) => " ";

    protected override void RunCommand(String actionParameter) => this.ActionImageChanged();
}