using System.Text.Json;

namespace TheAdventure;

public sealed class SaveDataStore
{
    private readonly string _filePath;

    public SaveDataStore()
    {
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TheAdventure");
        Directory.CreateDirectory(directory);
        _filePath = Path.Combine(directory, "wordle_save.json");
    }

    public async Task<WordleStats> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new WordleStats();
        }

        var json = await File.ReadAllTextAsync(_filePath).ConfigureAwait(false);
        return JsonSerializer.Deserialize<WordleStats>(json) ?? new WordleStats();
    }

    public async Task SaveAsync(WordleStats stats)
    {
        var json = JsonSerializer.Serialize(stats, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json).ConfigureAwait(false);
    }
}
