using BepInEx.Configuration;

namespace FertilityVisualizer;

public static class Settings
{
    public static ConfigEntry<string> format;

    public static string Format
    {
        get { return format.Value; }
        set { format.Value = value; }
    }
}
