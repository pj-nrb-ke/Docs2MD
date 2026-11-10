namespace Docs2MD;

using System.Reflection;

/// <summary>
/// App version (from Directory.Build.props via the assembly), the bundled
/// CHANGELOG.md, and the "last version the user has seen" marker used to auto-show
/// What's New once after an update.
/// </summary>
internal static class AppInfo
{
    /// <summary>SemVer version, e.g. "1.0.0".</summary>
    public static string Version
    {
        get
        {
            var v = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);
            return $"{v.Major}.{v.Minor}.{v.Build}";
        }
    }

    /// <summary>The CHANGELOG.md bundled into this build (always matches the running version).</summary>
    public static string Changelog
    {
        get
        {
            var asm = Assembly.GetExecutingAssembly();
            var name = asm.GetManifestResourceNames()
                          .FirstOrDefault(n => n.EndsWith("CHANGELOG.md", StringComparison.OrdinalIgnoreCase));
            if (name is null) return "# Docs2MD\n\nChangelog unavailable in this build.";
            using var stream = asm.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }

    // Kept separate from settings.json so routine settings saves never disturb it.
    private static string SeenPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Docs2MD", "last-seen-version.txt");

    /// <summary>True when the current version differs from the last one the user saw (incl. first run).</summary>
    public static bool IsNewVersion()
    {
        try { return !File.Exists(SeenPath) || File.ReadAllText(SeenPath).Trim() != Version; }
        catch { return false; }   // never block startup on a marker read
    }

    public static void MarkSeen()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SeenPath)!);
            File.WriteAllText(SeenPath, Version);
        }
        catch { /* best-effort */ }
    }
}
