namespace MayorAbsoluteAuthority;

public sealed class ModConfig
{
    public string MayorTitle { get; set; } = "Thị trưởng";
    public bool ShowMayorWelcome { get; set; } = true;
    public bool EnableMayorConsoleCommands { get; set; } = true;
    public bool EnableAutoEnchant { get; set; } = false;
    public int TargetEnchantLevel { get; set; } = 255;
    public bool AutoEnchantOnlyWhenForgeAvailable { get; set; } = true;
    public string OpenMayorMenuKey { get; set; } = "M";
}
