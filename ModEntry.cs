using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace MayorAbsoluteAuthority;

public sealed class ModEntry : Mod
{
    private const string SaveKey = "mayor-state-v1";
    private ModConfig Config = null!;
    private MayorSaveData State = new();

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();
        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        helper.Events.GameLoop.Saving += OnSaving;
        helper.Events.GameLoop.DayStarted += OnDayStarted;
        helper.Events.Input.ButtonPressed += OnButtonPressed;

        if (Config.EnableMayorConsoleCommands)
            helper.ConsoleCommands.Add("mayor", "Bảng điều hành: /mayor, /mayor appoint <chuc-vu> <ten>, /mayor dismiss <chuc-vu>, /mayor title <chuc-danh>.", OnMayorCommand);

        Monitor.Log("Mayor: Absolute Authority 0.2.0 đã khởi động.", LogLevel.Info);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        State = Helper.Data.ReadSaveData<MayorSaveData>(SaveKey) ?? new MayorSaveData();
        if (string.IsNullOrWhiteSpace(State.MayorName))
            State.MayorName = Game1.player.Name;
    }

    private void OnSaving(object? sender, SavingEventArgs e)
    {
        Helper.Data.WriteSaveData(SaveKey, State);
    }

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        if (!Config.ShowMayorWelcome || !Context.IsWorldReady)
            return;

        Game1.addHUDMessage(new HUDMessage(
            $"{State.MayorTitle} {State.MayorName}: chúc thị trấn một ngày tốt lành!",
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

        if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            ShowMayorMenu();
            return;
        }

        if (args[0].Equals("title", StringComparison.OrdinalIgnoreCase) && args.Length >= 2)
        {
            State.MayorTitle = string.Join(" ", args.Skip(1));
            Monitor.Log($"Đã đổi chức danh thành: {State.MayorTitle}", LogLevel.Info);
            return;
        }

        if (args[0].Equals("appoint", StringComparison.OrdinalIgnoreCase) && args.Length >= 3)
        {
            string role = args[1].ToLowerInvariant();
            string person = string.Join(" ", args.Skip(2));
            State.Officials[role] = person;
            Monitor.Log($"Đã bổ nhiệm {person} vào chức vụ {role}. Đây là hồ sơ chức vụ trong mod, chưa thay đổi lịch trình NPC.", LogLevel.Info);
            return;
        }

        if (args[0].Equals("dismiss", StringComparison.OrdinalIgnoreCase) && args.Length == 2)
        {
            string role = args[1].ToLowerInvariant();
            if (State.Officials.Remove(role))
                Monitor.Log($"Đã bãi nhiệm chức vụ {role}.", LogLevel.Info);
            else
                Monitor.Log($"Không tìm thấy chức vụ {role}.", LogLevel.Warn);
            return;
        }

        Monitor.Log("Cú pháp: /mayor | /mayor title <chức danh> | /mayor appoint <chức vụ> <tên> | /mayor dismiss <chức vụ>", LogLevel.Info);
    }

    private void ShowMayorMenu()
    {
        string officials = State.Officials.Count == 0
            ? "Chưa bổ nhiệm chức vụ nào."
            : string.Join("\n", State.Officials.Select(pair => $"{pair.Key}: {pair.Value}"));

        Game1.drawObjectDialogue(
            "BẢNG ĐIỀU HÀNH THỊ TRƯỞNG\n\n" +
            $"Chức danh: {State.MayorTitle}\n" +
            $"Người giữ chức: {State.MayorName}\n\n" +
            "Bộ máy chính quyền:\n" + officials + "\n\n" +
            "Lệnh: /mayor appoint <chức vụ> <tên>\n" +
            "/mayor dismiss <chức vụ>\n/mayor title <chức danh>\n\n" +
            "Hồ sơ chức vụ được lưu theo từng bản save. Việc bổ nhiệm hiện chưa thay đổi hành vi NPC hoặc thay Lewis trong cốt truyện.");
    }
}
