namespace SerialMonitor.Blazor.Core;

// Порядок значений сохранён для совместимости со старым settings.json:
// 0 = Dark, 1 = Light, 2 = Cyberpunk, 3 = WinXp, 4 = Anime.
public enum ThemeKind
{
    Dark,
    Light,
    Cyberpunk,
    WinXp,
    Anime,
}

// Пять тем интерфейса по системе тем из Skills (light / dark / cyberpunk / winxp / anime).
// CSS-токены живут в wwwroot/css/app.css; здесь — только то, что нужно для отрисовки SVG-графика
// и палитры новых каналов.
public static class Theme
{
    public static ThemeKind Kind = ThemeKind.Cyberpunk;

    public static readonly string[] ThemeNames = { "light", "dark", "cyberpunk", "winxp", "anime" };

    private static readonly string[] CyberPalette =
    {
        "#2cc9ff", "#ff2ea6", "#a8ff3e", "#b04dff",
        "#ff3b5c", "#ffd319", "#00ffc8", "#ff7a18",
    };

    private static readonly string[] DarkPalette =
    {
        "#6ea8ff", "#e06c9f", "#5cc98a", "#f0a35c",
        "#b39ddb", "#4dd0e1", "#ffd54f", "#ef5350",
    };

    private static readonly string[] LightPalette =
    {
        "#1e6fba", "#c2185b", "#2e7d32", "#d35400",
        "#7b3fa0", "#00838f", "#b58900", "#c62828",
    };

    private static readonly string[] WinXpPalette =
    {
        "#1e6fba", "#298d49", "#d64541", "#e67e22",
        "#8e44ad", "#16a085", "#b7950b", "#e84393",
    };

    private static readonly string[] AnimePalette =
    {
        "#94c83c", "#b39ddb", "#e090b0", "#8f86d6",
        "#e0a07a", "#7bd4c8", "#f2c94c", "#ff8fab",
    };

    public static string[] Palette => Kind switch
    {
        ThemeKind.Light => LightPalette,
        ThemeKind.Dark => DarkPalette,
        ThemeKind.WinXp => WinXpPalette,
        ThemeKind.Anime => AnimePalette,
        _ => CyberPalette,
    };

    public static string CssName => Kind switch
    {
        ThemeKind.Dark => "dark",
        ThemeKind.Light => "light",
        ThemeKind.WinXp => "winxp",
        ThemeKind.Anime => "anime",
        _ => "cyberpunk",
    };

    public static ThemeKind FromName(string? name) => name switch
    {
        "dark" => ThemeKind.Dark,
        "light" => ThemeKind.Light,
        "winxp" => ThemeKind.WinXp,
        "anime" => ThemeKind.Anime,
        _ => ThemeKind.Cyberpunk,
    };

    private static bool IsLightPlot => Kind is ThemeKind.Light or ThemeKind.WinXp;

    public static string Background => Kind switch
    {
        ThemeKind.Light => "#ffffff",
        ThemeKind.Dark => "#131922",
        ThemeKind.WinXp => "#ece9d8",
        ThemeKind.Anime => "#0d0a1c",
        _ => "#000000",
    };

    public static string PlotBackground => Kind switch
    {
        ThemeKind.Light or ThemeKind.WinXp => "#ffffff",
        ThemeKind.Dark => "#0d131b",
        ThemeKind.Anime => "#120e26",
        _ => "#000000",
    };

    public static string Grid => Kind switch
    {
        ThemeKind.Light or ThemeKind.WinXp => "#e2e8f0",
        ThemeKind.Dark => "#223042",
        ThemeKind.Anime => "#2a2153",
        _ => "#122a3a",
    };

    public static string Axis => Kind switch
    {
        ThemeKind.Light or ThemeKind.WinXp => "#8a9bb0",
        ThemeKind.Dark => "#5f7d9e",
        ThemeKind.Anime => "#7d6fc0",
        _ => "#2cc9ff",
    };

    public static string Text => Kind switch
    {
        ThemeKind.Light or ThemeKind.WinXp => "#334155",
        ThemeKind.Dark => "#c9d6e6",
        ThemeKind.Anime => "#d9d2f5",
        _ => "#d6d6d6",
    };

    public static string MarkerA => IsLightPlot ? "#0b8fb0" : "#00e5ff";
    public static string MarkerB => IsLightPlot ? "#c2185b" : "#ff2bd6";
    public static string MarkerDelta => IsLightPlot ? "#8a6100" : "#f4f45c";
    public static string LiveMarker => IsLightPlot ? "#c25e00" : "#ff9f1a";
}
