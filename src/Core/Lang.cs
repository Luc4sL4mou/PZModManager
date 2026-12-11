namespace PZModManager.Core;

// Native dialog language; the HTML interface uses its own dictionary.
public static class Lang
{
    static string FilePath => Path.Combine(GamePaths.DataDir, "lang.txt");
    public static string Current { get; private set; } = Load();
    public static bool En => Current != "pt";
    static string Normalize(string lang) => lang is "pt" or "ru" ? lang : "en";

    static string Load()
    {
        try { return File.Exists(FilePath) ? Normalize(File.ReadAllText(FilePath).Trim()) : "en"; }
        catch { return "en"; }
    }

    public static void Set(string lang)
    {
        Current = Normalize(lang);
        try { File.WriteAllText(FilePath, Current); } catch { }
    }

    public static string T(string pt, string en, string? ru = null) =>
        Current == "ru" ? ru ?? en : Current == "pt" ? pt : en;
}
