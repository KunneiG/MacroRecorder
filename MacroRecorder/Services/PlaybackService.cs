using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using MacroRecorder.Models;

namespace MacroRecorder.Services;

public class PlaybackService
{
    private CancellationTokenSource? _cts;
    public bool IsPlaying { get; private set; }

    public async Task StartAsync(ObservableCollection<InputEvent> events, double speed)
    {
        if (events.Count == 0 || IsPlaying) return;

        IsPlaying = true;
        _cts = new CancellationTokenSource();

        try
        {
            await Task.Run(async () =>
            {
                foreach (var ev in events)
                {
                    if (_cts.Token.IsCancellationRequested) break;

                    int delay = (int)(ev.DelayMs / speed);
                    if (delay > 0) await Task.Delay(delay, _cts.Token);

                    InputSimulator.Execute(ev);
                }
            }, _cts.Token);
        }
        catch (OperationCanceledException) { }
        finally
        {
            IsPlaying = false;
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        IsPlaying = false;
    }
}