namespace MayorAbsoluteAuthority;

public sealed class ModConfig
{
    public string MayorTitle { get; set; } = "Thị trưởng";
    public bool ShowMayorWelcome { get; set; } = true;
    public bool EnableMayorConsoleCommands { get; set; } = true;
    public bool EnableAutoEnchant { get; set; } = true;
    public string OpenMayorMenuKey { get; set; } = "M";
}
