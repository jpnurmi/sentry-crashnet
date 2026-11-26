using System.Text.Json.Nodes;

namespace Sentry.Crash;

internal sealed record Settings(string? Dsn, string? CrashReporterPath)
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sentry-crashnet", "settings.json");

    public static Settings Load()
    {
        try
        {
            var json = JsonNode.Parse(File.ReadAllText(FilePath));
            return new Settings(json?["dsn"]?.GetValue<string>(), json?["crashReporterPath"]?.GetValue<string>());
        }
        catch (Exception)
        {
            return new Settings(null, null);
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        var json = new JsonObject { ["dsn"] = Dsn, ["crashReporterPath"] = CrashReporterPath };
        File.WriteAllText(FilePath, json.ToJsonString());
    }
}
