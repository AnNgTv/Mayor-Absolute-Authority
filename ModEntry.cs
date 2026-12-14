using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace MayorAbsoluteAuthority;

public sealed class ModEntry : Mod
{
    private ModConfig Config = null!;

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();
        helper.Events.GameLoop.DayStarted += OnDayStarted;
        helper.Events.Input.ButtonPressed += OnButtonPressed;

        if (Config.EnableMayorConsoleCommands)
            helper.ConsoleCommands.Add("mayor", "Mở bảng điều khiển thị trưởng.", OnMayorCommand);

        Monitor.Log("Mayor: Absolute Authority đã khởi động. Đây là bản nền thử nghiệm.", LogLevel.Info);
    }

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        if (Config.ShowMayorWelcome && Context.IsWorldReady)
            Game1.addHUDMessage(new HUDMessage(
                Config.MayorTitle + " " + Game1.player.Name + ": chúc thị trấn một ngày tốt lành!",
                HUDMessage.newQuest_type));
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || !Config.OpenMayorMenuKey.Equals(e.Button.ToString(), StringComparison.OrdinalIgnoreCase))
            return;
        ShowMayorMenu();
    }

    private void OnMayorCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            Monitor.Log("Hãy tải một bản lưu trước khi dùng lệnh này.", LogLevel.Warn);
            return;
        }
        ShowMayorMenu();
    }

    private void ShowMayorMenu()
    {
        Game1.drawObjectDialogue(
            "BẢNG ĐIỀU HÀNH THỊ TRƯỞNG\n\n" +
            "Chức danh: " + Config.MayorTitle + " " + Game1.player.Name + "\n" +
            "Trạng thái: Bản nền đang hoạt động\n\n" +
            "Các phân hệ chính quyền, NPC, kinh tế, xây dựng và enchant sẽ được triển khai theo từng giai đoạn.\n\n" +
            "Lưu ý: Lewis và dữ liệu cốt truyện chưa bị thay đổi trong bản thử nghiệm này.");
    }
}
