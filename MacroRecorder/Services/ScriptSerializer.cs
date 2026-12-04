using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using MacroRecorder.Models;

namespace MacroRecorder.Services;

public static class ScriptSerializer
{
    public static void Save(string path, ObservableCollection<InputEvent> events)
    {
        var json = JsonSerializer.Serialize(events, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }

    public static ObservableCollection<InputEvent>? Load(string path)
    {
        if (!File.Exists(path)) return null;
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<ObservableCollection<InputEvent>>(json);
    }
}