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
        Monitor.Log("Mayor: Absolute Authority 0.4.0 đã khởi động.", LogLevel.Info);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        State = Helper.Data.ReadSaveData<MayorSaveData>(SaveKey) ?? new MayorSaveData();
        State.Officials ??= new Dictionary<string, string>();
        State.BudgetHistory ??= new List<string>();
        State.Ordinances ??= new Dictionary<string, MayorOrdinance>();
        if (string.IsNullOrWhiteSpace(State.MayorName)) State.MayorName = Game1.player.Name;
        if (string.IsNullOrWhiteSpace(State.MayorTitle)) State.MayorTitle = Config.MayorTitle;
    }

    private void OnSaving(object? sender, SavingEventArgs e) => Helper.Data.WriteSaveData(SaveKey, State);

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        if (Config.ShowMayorWelcome && IsOrdinanceEnabled("welcome") && Context.IsWorldReady)
            Game1.addHUDMessage(new HUDMessage($"{State.MayorTitle} {State.MayorName}: chúc thị trấn một ngày tốt lành!", HUDMessage.newQuest_type));
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (Context.IsWorldReady && Config.OpenMayorMenuKey.Equals(e.Button.ToString(), StringComparison.OrdinalIgnoreCase))
            ShowMayorMenu();
    }

    private bool IsOrdinanceEnabled(string id) =>
        !State.Ordinances.TryGetValue(id, out MayorOrdinance? ordinance) || ordinance.Enabled;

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
            Monitor.Log(State.Officials.Remove(role) ? $"Đã bãi nhiệm chức vụ {role}." : $"Không tìm thấy chức vụ {role}.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("budget", StringComparison.OrdinalIgnoreCase))
        {
            HandleBudgetCommand(args.Skip(1).ToArray());
            return;
        }
        if (args[0].Equals("decree", StringComparison.OrdinalIgnoreCase))
        {
            HandleDecreeCommand(args.Skip(1).ToArray());
            return;
        }
        Monitor.Log("Cú pháp: /mayor | title <chức danh> | appoint <chức vụ> <tên> | dismiss <chức vụ> | budget ... | decree ...", LogLevel.Info);
    }

    private void HandleDecreeCommand(string[] args)
    {
        if (args.Length == 0 || args[0].Equals("list", StringComparison.OrdinalIgnoreCase))
        {
            if (State.Ordinances.Count == 0)
                Monitor.Log("Chưa có sắc lệnh. Dùng /mayor decree add <id> <tên>.", LogLevel.Info);
            foreach (var pair in State.Ordinances.OrderBy(p => p.Key))
                Monitor.Log($"{pair.Key}: {pair.Value.Title} [{(pair.Value.Enabled ? "ĐANG BẬT" : "ĐANG TẮT")}]", LogLevel.Info);
            return;
        }
        if (args[0].Equals("add", StringComparison.OrdinalIgnoreCase) && args.Length >= 3)
        {
            string id = args[1].Trim().ToLowerInvariant();
            if (id.Length > 24 || id.Length == 0 || id.Any(ch => !char.IsLetterOrDigit(ch) && ch != '-' && ch != '_'))
            {
                Monitor.Log("ID chỉ được chứa chữ, số, dấu gạch ngang hoặc gạch dưới; tối đa 24 ký tự.", LogLevel.Warn);
                return;
            }
            if (State.Ordinances.ContainsKey(id))
            {
                Monitor.Log($"Sắc lệnh '{id}' đã tồn tại.", LogLevel.Warn);
                return;
            }
            string title = string.Join(" ", args.Skip(2)).Trim();
            State.Ordinances[id] = new MayorOrdinance { Title = title, Enabled = true };
            Monitor.Log($"Đã tạo sắc lệnh '{title}' ({id}).", LogLevel.Info);
            if (id != "welcome")
                Monitor.Log("Sắc lệnh tùy chỉnh hiện chỉ lưu hồ sơ và trạng thái, chưa tự áp dụng hiệu ứng gameplay.", LogLevel.Alert);
            return;
        }
        if (args[0].Equals("toggle", StringComparison.OrdinalIgnoreCase) && args.Length == 2)
        {
            string id = args[1].ToLowerInvariant();
            if (!State.Ordinances.TryGetValue(id, out MayorOrdinance? ordinance))
            {
                Monitor.Log($"Không tìm thấy sắc lệnh '{id}'.", LogLevel.Warn);
                return;
            }
            ordinance.Enabled = !ordinance.Enabled;
            Monitor.Log($"Sắc lệnh '{ordinance.Title}' hiện {(ordinance.Enabled ? "được bật" : "đã tắt")}.", LogLevel.Info);
            if (id == "welcome") Monitor.Log("Sắc lệnh này điều khiển lời chào thị trưởng đầu ngày.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("remove", StringComparison.OrdinalIgnoreCase) && args.Length == 2)
        {
            string id = args[1].ToLowerInvariant();
            Monitor.Log(State.Ordinances.Remove(id) ? $"Đã xóa sắc lệnh '{id}'." : $"Không tìm thấy sắc lệnh '{id}'.", LogLevel.Info);
            return;
        }
        Monitor.Log("Cú pháp: /mayor decree list | add <id> <tên> | toggle <id> | remove <id>. ID 'welcome' điều khiển lời chào đầu ngày.", LogLevel.Info);
    }

    private void HandleBudgetCommand(string[] args)
    {
        if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            Monitor.Log($"Ngân sách thị trấn: {State.BudgetBalance:N0}g", LogLevel.Info);
            return;
        }
        if (args.Length < 2 ||
            (!args[0].Equals("add", StringComparison.OrdinalIgnoreCase) && !args[0].Equals("spend", StringComparison.OrdinalIgnoreCase)) ||
            !long.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out long amount) || amount <= 0)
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
        State.BudgetHistory.Add($"{Game1.Date}: {(isDeposit ? "+" : "-")}{amount:N0}g | {reason}");
        if (State.BudgetHistory.Count > 30) State.BudgetHistory.RemoveAt(0);
        Monitor.Log($"{(isDeposit ? "Đã ghi thu" : "Đã ghi chi")} {amount:N0}g. Số dư: {State.BudgetBalance:N0}g.", LogLevel.Info);
    }

    private void ShowMayorMenu()
    {
        string officials = State.Officials.Count == 0 ? "Chưa bổ nhiệm chức vụ nào." :
            string.Join("\n", State.Officials.Select(pair => $"{pair.Key}: {pair.Value}"));
        string history = State.BudgetHistory.Count == 0 ? "Chưa có giao dịch." :
            string.Join("\n", State.BudgetHistory.TakeLast(5));
        string ordinances = State.Ordinances.Count == 0 ? "Chưa ban hành sắc lệnh nào." :
            string.Join("\n", State.Ordinances.OrderBy(p => p.Key).Select(p => $"{p.Value.Title}: {(p.Value.Enabled ? "BẬT" : "TẮT")} [{p.Key}]"));
        Game1.drawObjectDialogue(
            "BẢNG ĐIỀU HÀNH THỊ TRƯỞNG\n\n" +
            $"Chức danh: {State.MayorTitle}\nNgười giữ chức: {State.MayorName}\n" +
            $"Ngân sách thị trấn: {State.BudgetBalance:N0}g\n\n" +
            "Bộ máy chính quyền:\n" + officials + "\n\n" +
            "Sắc lệnh:\n" + ordinances + "\n\n" +
            "Giao dịch ngân sách gần đây:\n" + history + "\n\n" +
            "Lệnh: /mayor decree list | add <id> <tên> | toggle <id> | remove <id>\n" +
            "Sắc lệnh tùy chỉnh hiện là hồ sơ quản trị; 'welcome' điều khiển lời chào đầu ngày.\n" +
            "Sổ ngân sách không tự thay đổi vàng người chơi.");
    }
}
