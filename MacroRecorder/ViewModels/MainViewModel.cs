using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using MacroRecorder.Models;
using MacroRecorder.Services;

namespace MacroRecorder.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly RecorderService _recorder = new();
    private readonly PlaybackService _playback = new();

    // Ссылка на коллекцию записывающего сервиса
    public ObservableCollection<InputEvent> Events => _recorder.Events;

    private string _statusText = "Ожидание";
    public string StatusText { get => _statusText; set { _statusText = value; OnPropertyChanged(); } }

    private double _playbackSpeed = 1.0;
    public double PlaybackSpeed { get => _playbackSpeed; set { _playbackSpeed = value; OnPropertyChanged(); } }

    public void StartRecording()
    {
        if (_playback.IsPlaying) _playback.Stop();
        _recorder.Start();
        StatusText = "🔴 Запись...";
    }

    public void StopRecording()
    {
        _recorder.Stop();
        StatusText = "Ожидание";
    }

    public async Task StartPlaybackAsync()
    {
        if (Events.Count == 0) return;

        StatusText = "▶ Воспроизведение...";
        await _playback.StartAsync(Events, PlaybackSpeed);
        StatusText = "Ожидание";
    }

    public void StopPlayback()
    {
        _playback.Stop();
        StatusText = "Ожидание";
    }

    public void SaveScript(string path)
    {
        ScriptSerializer.Save(path, Events);
        StatusText = $"Сохранено: {Path.GetFileName(path)}";
    }

    public void LoadScript(string path)
    {
        var loaded = ScriptSerializer.Load(path);
        if (loaded != null)
        {
            Events.Clear();
            foreach (var ev in loaded) Events.Add(ev);
            StatusText = $"Загружено событий: {Events.Count}";
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}