using System.Globalization;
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
            Helper.ConsoleCommands.Add("mayor", "Bảng điều hành thị trưởng. Dùng /mayor để xem cú pháp.", OnMayorCommand);

        Monitor.Log("Mayor: Absolute Authority 0.3.0 đã khởi động.", LogLevel.Info);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        State = Helper.Data.ReadSaveData<MayorSaveData>(SaveKey) ?? new MayorSaveData();
        State.Officials ??= new Dictionary<string, string>();
        State.BudgetHistory ??= new List<string>();

        if (string.IsNullOrWhiteSpace(State.MayorName))
            State.MayorName = Game1.player.Name;
        if (string.IsNullOrWhiteSpace(State.MayorTitle))
            State.MayorTitle = Config.MayorTitle;
    }

    private void OnSaving(object? sender, SavingEventArgs e) => Helper.Data.WriteSaveData(SaveKey, State);

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        if (Config.ShowMayorWelcome && Context.IsWorldReady)
            Game1.addHUDMessage(new HUDMessage($"{State.MayorTitle} {State.MayorName}: chúc thị trấn một ngày tốt lành!", HUDMessage.newQuest_type));
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (Context.IsWorldReady && Config.OpenMayorMenuKey.Equals(e.Button.ToString(), StringComparison.OrdinalIgnoreCase))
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
            Monitor.Log($"Đã lưu bổ nhiệm {person} vào chức vụ {role}.", LogLevel.Info);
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

        if (args[0].Equals("budget", StringComparison.OrdinalIgnoreCase))
        {
            HandleBudgetCommand(args.Skip(1).ToArray());
            return;
        }

        Monitor.Log("Cú pháp: /mayor | /mayor title <chức danh> | /mayor appoint <chức vụ> <tên> | /mayor dismiss <chức vụ> | /mayor budget [add|spend] <số tiền> [lý do]", LogLevel.Info);
    }

    private void HandleBudgetCommand(string[] args)
    {
        if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            Monitor.Log($"Ngân sách thị trấn: {State.BudgetBalance:N0}g", LogLevel.Info);
            return;
        }

        if (args.Length < 2 ||
            (!args[0].Equals("add", StringComparison.OrdinalIgnoreCase) &&
             !args[0].Equals("spend", StringComparison.OrdinalIgnoreCase)) ||
            !long.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out long amount) ||
            amount <= 0)
        {
            Monitor.Log("Cú pháp: /mayor budget | /mayor budget add <số tiền> [lý do] | /mayor budget spend <số tiền> [lý do]", LogLevel.Warn);
            return;
        }

        bool isDeposit = args[0].Equals("add", StringComparison.OrdinalIgnoreCase);
        string reason = args.Length > 2 ? string.Join(" ", args.Skip(2)) : (isDeposit ? "Khoản thu" : "Khoản chi");

        if (isDeposit)
        {
            if (State.BudgetBalance > long.MaxValue - amount)
            {
                Monitor.Log("Số dư vượt giới hạn lưu trữ.", LogLevel.Error);
                return;
            }
            State.BudgetBalance += amount;
        }
        else
        {
            if (State.BudgetBalance < amount)
            {
                Monitor.Log($"Ngân sách không đủ. Hiện có {State.BudgetBalance:N0}g.", LogLevel.Warn);
                return;
            }
            State.BudgetBalance -= amount;
        }

        string entry = $"{Game1.Date}: {(isDeposit ? "+" : "-")}{amount:N0}g | {reason}";
        State.BudgetHistory.Add(entry);
        if (State.BudgetHistory.Count > 30)
            State.BudgetHistory.RemoveAt(0);

        Monitor.Log($"{(isDeposit ? "Đã ghi thu" : "Đã ghi chi")} {amount:N0}g. Số dư: {State.BudgetBalance:N0}g.", LogLevel.Info);
    }

    private void ShowMayorMenu()
    {
        string officials = State.Officials.Count == 0 ? "Chưa bổ nhiệm chức vụ nào." :
            string.Join("\n", State.Officials.Select(pair => $"{pair.Key}: {pair.Value}"));
        string history = State.BudgetHistory.Count == 0 ? "Chưa có giao dịch." :
            string.Join("\n", State.BudgetHistory.TakeLast(5));
        Game1.drawObjectDialogue(
            "BẢNG ĐIỀU HÀNH THỊ TRƯỞNG\n\n" +
            $"Chức danh: {State.MayorTitle}\nNgười giữ chức: {State.MayorName}\n" +
            $"Ngân sách thị trấn: {State.BudgetBalance:N0}g\n\n" +
            "Bộ máy chính quyền:\n" + officials + "\n\n" +
            "Giao dịch ngân sách gần đây:\n" + history + "\n\n" +
            "Lệnh ngân sách: /mayor budget add|spend <số tiền> [lý do]\n" +
            "Các khoản thu/chi hiện chỉ là sổ ngân sách riêng, không tự thay đổi vàng của người chơi.");
    }
}
