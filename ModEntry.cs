using System.Globalization;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Menus;

namespace MayorAbsoluteAuthority;

public sealed class ModEntry : Mod
{
    private const string SaveKey = "mayor-state-v1";
    private ModConfig Config = null!;
    private MayorSaveData State = new();
    private bool OpenMayorMenuOnNextTick;
    private bool WaitingForMayorKeyRelease;

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();
        Config.MayorTitle ??= "Thị trưởng";
        Config.OpenMayorMenuKey ??= "M";
        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        helper.Events.GameLoop.Saving += OnSaving;
        helper.Events.GameLoop.DayStarted += OnDayStarted;
        helper.Events.Input.ButtonPressed += OnButtonPressed;
        helper.Events.Input.ButtonReleased += OnButtonReleased;
        helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        Log("Mayor: Absolute Authority 1.1.2 đã khởi động.", LogLevel.Info);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        State = Helper.Data.ReadSaveData<MayorSaveData>(SaveKey) ?? new MayorSaveData();
        State.Officials ??= new Dictionary<string, string>();
        State.BudgetHistory ??= new List<string>();
        State.Ordinances ??= new Dictionary<string, MayorOrdinance>();
        State.BudgetBalance = Math.Max(0L, State.BudgetBalance);
        State.TaxRatePercent = Math.Clamp(State.TaxRatePercent, 0m, 100m);
        State.DailyTaxFlatAmount = Math.Max(0, State.DailyTaxFlatAmount);
        State.DailyTaxCap = Math.Max(0, State.DailyTaxCap);
        State.LastTaxBalance = Math.Max(0, State.LastTaxBalance);
        State.WelfareDailyPayment = Math.Max(0, State.WelfareDailyPayment);
        State.MorningStaminaRecovery = Math.Max(0f, State.MorningStaminaRecovery);
        SyncOfficialNpcTags();
        if (string.IsNullOrWhiteSpace(State.MayorName)) State.MayorName = Game1.player.Name;
        if (string.IsNullOrWhiteSpace(State.MayorTitle)) State.MayorTitle = Config.MayorTitle;
    }

    private void OnSaving(object? sender, SavingEventArgs e) => Helper.Data.WriteSaveData(SaveKey, State);

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        ProcessDailyTax();
        ApplyDailyPolicies();
        SyncOfficialNpcTags();
        if (Config.EnableAutoEnchant) AutoEnchantFarmingTools();
        if (Config.ShowMayorWelcome && IsOrdinanceEnabled("welcome") && Context.IsWorldReady)
            Game1.addHUDMessage(new HUDMessage($"{State.MayorTitle} {State.MayorName}: chúc thị trấn một ngày tốt lành!", HUDMessage.newQuest_type));
    }

    private bool IsMayorMenuKey(SButton button) =>
        Config.OpenMayorMenuKey.Equals(button.ToString(), StringComparison.OrdinalIgnoreCase);

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || !IsMayorMenuKey(e.Button))
            return;

        // Block the vanilla map action, but wait until the key is released
        // before opening a menu. This prevents the same key press from
        // immediately dismissing the newly-created dialogue on mobile.
        Helper.Input.Suppress(e.Button);
        if (Game1.activeClickableMenu == null)
            WaitingForMayorKeyRelease = true;
    }

    private void OnButtonReleased(object? sender, ButtonReleasedEventArgs e)
    {
        if (!WaitingForMayorKeyRelease || !IsMayorMenuKey(e.Button))
            return;

        Helper.Input.Suppress(e.Button);
        WaitingForMayorKeyRelease = false;
        OpenMayorMenuOnNextTick = true;
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!OpenMayorMenuOnNextTick)
            return;

        OpenMayorMenuOnNextTick = false;
        if (Context.IsWorldReady && Game1.activeClickableMenu == null)
            ShowMayorMenu();
    }

    private bool IsOrdinanceEnabled(string id) =>
        !State.Ordinances.TryGetValue(id, out MayorOrdinance? ordinance) || ordinance.Enabled;

    private void Log(string message, LogLevel level)
    {
        Monitor.Log(message, level);
        if (Context.IsWorldReady && level >= LogLevel.Warn)
            Game1.addHUDMessage(new HUDMessage(message, HUDMessage.error_type));
    }

    private void OnMayorCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            Log("Hãy tải một bản lưu trước khi dùng lệnh này.", LogLevel.Warn);
            return;
        }
        if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            ShowMayorMenu();
            return;
        }
        if (args[0].Equals("help", StringComparison.OrdinalIgnoreCase))
        {
            ShowMayorHelp();
            return;
        }
        if (args[0].Equals("title", StringComparison.OrdinalIgnoreCase) && args.Length >= 2)
        {
            State.MayorTitle = string.Join(" ", args.Skip(1));
            Log($"Đã đổi chức danh thành: {State.MayorTitle}", LogLevel.Info);
            return;
        }
        if (args[0].Equals("appoint", StringComparison.OrdinalIgnoreCase) && args.Length >= 3)
        {
            string role = args[1].Trim().ToLowerInvariant();
            string person = string.Join(" ", args.Skip(2)).Trim();
            if (role.Length == 0 || role.Length > 24 ||
                role.Any(ch => !char.IsLetterOrDigit(ch) && ch != '-' && ch != '_') ||
                person.Length == 0)
            {
                Log("Chức vụ chỉ dùng chữ, số, dấu gạch ngang hoặc gạch dưới (tối đa 24 ký tự).", LogLevel.Warn);
                return;
            }
            NPC? npc = Game1.getCharacterFromName(person);
            if (npc == null)
            {
                Log($"Không tìm thấy NPC '{person}'. Hãy dùng tên NPC trong game.", LogLevel.Warn);
                return;
            }
            string markerKey = $"{ModManifest.UniqueID}/official-role";
            if (State.Officials.TryGetValue(role, out string? previousHolder) &&
                !previousHolder.Equals(npc.Name, StringComparison.OrdinalIgnoreCase))
            {
                NPC? previousNpc = Game1.getCharacterFromName(previousHolder);
                if (previousNpc != null &&
                    previousNpc.modData.TryGetValue(markerKey, out string previousMarker) &&
                    previousMarker.Equals(role, StringComparison.OrdinalIgnoreCase))
                    previousNpc.modData.Remove(markerKey);
            }

            string? previousRole = State.Officials.FirstOrDefault(pair =>
                pair.Value.Equals(npc.Name, StringComparison.OrdinalIgnoreCase)).Key;
            if (previousRole != null && !previousRole.Equals(role, StringComparison.OrdinalIgnoreCase))
                State.Officials.Remove(previousRole);

            State.Officials[role] = npc.Name;
            npc.modData[$"{ModManifest.UniqueID}/official-role"] = role;
            Log($"Đã bổ nhiệm NPC {npc.displayName} vào chức vụ {role}. Dấu chức vụ đã được lưu trên dữ liệu NPC.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("dismiss", StringComparison.OrdinalIgnoreCase) && args.Length == 2)
        {
            string role = args[1].ToLowerInvariant();
            if (State.Officials.TryGetValue(role, out string? person))
            {
                NPC? npc = Game1.getCharacterFromName(person);
                if (npc != null)
                {
                    string key = $"{ModManifest.UniqueID}/official-role";
                    if (npc.modData.TryGetValue(key, out string currentRole) &&
                        currentRole.Equals(role, StringComparison.OrdinalIgnoreCase))
                        npc.modData.Remove(key);
                }
                State.Officials.Remove(role);
                Log($"Đã bãi nhiệm {person} khỏi chức vụ {role}.", LogLevel.Info);
            }
            else Log($"Không tìm thấy chức vụ {role}.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("budget", StringComparison.OrdinalIgnoreCase))
        {
            HandleBudgetCommand(args.Skip(1).ToArray());
            return;
        }
        if (args[0].Equals("tax", StringComparison.OrdinalIgnoreCase))
        {
            HandleTaxCommand(args.Skip(1).ToArray());
            return;
        }
        if (args[0].Equals("fund", StringComparison.OrdinalIgnoreCase))
        {
            HandleFundCommand(args.Skip(1).ToArray());
            return;
        }
        if (args[0].Equals("policy", StringComparison.OrdinalIgnoreCase))
        {
            HandlePolicyCommand(args.Skip(1).ToArray());
            return;
        }
        if (args[0].Equals("enchant", StringComparison.OrdinalIgnoreCase))
        {
            HandleEnchantCommand(args.Skip(1).ToArray());
            return;
        }
        if (args[0].Equals("officials", StringComparison.OrdinalIgnoreCase))
        {
            ShowOfficials();
            return;
        }
        if (args[0].Equals("decree", StringComparison.OrdinalIgnoreCase))
        {
            HandleDecreeCommand(args.Skip(1).ToArray());
            return;
        }
        Log("Lệnh không hợp lệ. Dùng /mayor help để xem toàn bộ lệnh.", LogLevel.Warn);
    }



    private void HandleEnchantCommand(string[] args)
    {
        if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            Log($"Tự động phù phép công cụ nông trại: {(Config.EnableAutoEnchant ? "BẬT" : "TẮT")}. Chỉ áp dụng cho công cụ chưa có phù phép.", LogLevel.Info);
            return;
        }
        if (args.Length == 1 && (args[0].Equals("on", StringComparison.OrdinalIgnoreCase) || args[0].Equals("off", StringComparison.OrdinalIgnoreCase)))
        {
            Config.EnableAutoEnchant = args[0].Equals("on", StringComparison.OrdinalIgnoreCase);
            Helper.WriteConfig(Config);
            Log($"Tự động phù phép đã {(Config.EnableAutoEnchant ? "bật" : "tắt")}.", LogLevel.Info);
            if (Config.EnableAutoEnchant) AutoEnchantFarmingTools();
            return;
        }
        if (args.Length == 1 && args[0].Equals("now", StringComparison.OrdinalIgnoreCase))
        {
            AutoEnchantFarmingTools();
            return;
        }
        Log("Cú pháp: /mayor enchant status | on | off | now", LogLevel.Info);
    }

    private void AutoEnchantFarmingTools()
    {
        if (!Context.IsWorldReady) return;
        int enchanted = 0;
        foreach (Item? item in Game1.player.Items)
        {
            if (item is not Tool tool || !IsFarmingTool(tool))
                continue;
            if (tool.enchantments.Count > 0)
                continue;

            List<BaseEnchantment> available = BaseEnchantment.GetAvailableEnchantments()
                .Where(enchantment => enchantment.CanApplyTo(tool))
                .ToList();
            if (available.Count == 0)
                continue;

            BaseEnchantment selected = available[Game1.random.Next(available.Count)];
            tool.AddEnchantment(selected);
            enchanted++;
        }

        Log(enchanted > 0
            ? $"Đã tự phù phép {enchanted} công cụ nông trại bằng phù phép hợp lệ trong game."
            : "Không có công cụ nông trại phù hợp cần phù phép.", LogLevel.Info);
    }

    private static bool IsFarmingTool(Tool tool)
    {
        string type = tool.GetType().Name;
        return type is "Axe" or "Hoe" or "Pickaxe" or "WateringCan" or "FishingRod" or "Pan";
    }

    private void SyncOfficialNpcTags()
    {
        if (!Context.IsWorldReady) return;
        string key = $"{ModManifest.UniqueID}/official-role";
        foreach (var pair in State.Officials.ToList())
        {
            NPC? npc = Game1.getCharacterFromName(pair.Value);
            if (npc == null) continue;
            npc.modData[key] = pair.Key;
        }
    }

    private void ShowOfficials()
    {
        if (State.Officials.Count == 0)
        {
            Log("Chưa bổ nhiệm quan chức. Dùng /mayor appoint <chức vụ> <tên NPC>.", LogLevel.Info);
            return;
        }
        foreach (var pair in State.Officials.OrderBy(p => p.Key))
        {
            NPC? npc = Game1.getCharacterFromName(pair.Value);
            string status = npc == null ? "NPC chưa được tìm thấy" : "NPC đã xác thực";
            Log($"{pair.Key}: {pair.Value} [{status}]", LogLevel.Info);
        }
        Log("Chức vụ được gắn vào modData của NPC; lịch trình và AI gốc chưa bị thay đổi.", LogLevel.Info);
    }

    private void ApplyDailyPolicies()
    {
        if (!Context.IsWorldReady) return;

        if (State.WelfarePolicyEnabled && State.BudgetBalance >= State.WelfareDailyPayment && State.WelfareDailyPayment > 0)
        {
            int payment = State.WelfareDailyPayment;
            if (Game1.player.Money <= int.MaxValue - payment)
            {
                State.BudgetBalance -= payment;
                Game1.player.Money += payment;
                AddBudgetHistory($"{Game1.Date}: -{payment:N0}g | Trợ cấp phúc lợi hằng ngày");
                Game1.addHUDMessage(new HUDMessage($"Phúc lợi thị trưởng: +{payment:N0}g", HUDMessage.newQuest_type));
            }
        }

        if (State.MorningRecoveryEnabled)
        {
            float before = Game1.player.Stamina;
            Game1.player.Stamina = Math.Min(Game1.player.MaxStamina, before + State.MorningStaminaRecovery);
            float recovered = Game1.player.Stamina - before;
            if (recovered > 0)
                Game1.addHUDMessage(new HUDMessage($"Chính sách y tế: +{recovered:0} năng lượng", HUDMessage.newQuest_type));
        }
    }

    private void HandlePolicyCommand(string[] args)
    {
        if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            Log($"Phúc lợi: {(State.WelfarePolicyEnabled ? "BẬT" : "TẮT")} | Trợ cấp/ngày: {State.WelfareDailyPayment:N0}g | Hồi phục buổi sáng: {(State.MorningRecoveryEnabled ? "BẬT" : "TẮT")} (+{State.MorningStaminaRecovery:0} năng lượng)", LogLevel.Info);
            return;
        }

        if (args.Length != 2 || (args[1].ToLowerInvariant() != "on" && args[1].ToLowerInvariant() != "off"))
        {
            Log("Cú pháp: /mayor policy status | welfare on|off | recovery on|off", LogLevel.Warn);
            return;
        }

        bool enabled = args[1].Equals("on", StringComparison.OrdinalIgnoreCase);
        if (args[0].Equals("welfare", StringComparison.OrdinalIgnoreCase))
        {
            State.WelfarePolicyEnabled = enabled;
            Log($"Chính sách trợ cấp phúc lợi đã {(enabled ? "bật" : "tắt")}. Chi trả vào đầu ngày nếu ngân sách đủ.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("recovery", StringComparison.OrdinalIgnoreCase))
        {
            State.MorningRecoveryEnabled = enabled;
            Log($"Chính sách hồi phục năng lượng buổi sáng đã {(enabled ? "bật" : "tắt")}.", LogLevel.Info);
            return;
        }

        Log("Chính sách hợp lệ: welfare, recovery.", LogLevel.Warn);
    }

    private void ProcessDailyTax()
    {
        if (!Context.IsWorldReady) return;
        int currentMoney = Math.Max(0, Game1.player.Money);
        string today = Game1.Date.TotalDays.ToString(CultureInfo.InvariantCulture);
        if (string.IsNullOrEmpty(State.LastTaxDay))
        {
            State.LastTaxDay = today;
            State.LastTaxBalance = currentMoney;
            return;
        }
        if (State.LastTaxDay == today) return;

        long netIncome = Math.Max(0L, (long)currentMoney - State.LastTaxBalance);
        long percentageTax = (long)Math.Floor(netIncome * State.TaxRatePercent / 100m);
        long requestedTax = Math.Min(State.DailyTaxCap, (long)State.DailyTaxFlatAmount + percentageTax);
        int collected = (int)Math.Min(currentMoney, Math.Max(0L, requestedTax));

        if (State.DailyTaxEnabled && collected > 0)
        {
            Game1.player.Money = currentMoney - collected;
            State.BudgetBalance = State.BudgetBalance > long.MaxValue - collected
                ? long.MaxValue : State.BudgetBalance + collected;
            State.BudgetHistory.Add($"{Game1.Date}: Thu thuế {collected:N0}g (thu nhập ròng {netIncome:N0}g)");
            if (State.BudgetHistory.Count > 30) State.BudgetHistory.RemoveAt(0);
            Game1.addHUDMessage(new HUDMessage($"Thuế thị trấn: -{collected:N0}g", HUDMessage.newQuest_type));
            Log($"Đã thu {collected:N0}g thuế. Ngân sách: {State.BudgetBalance:N0}g.", LogLevel.Info);
        }
        State.LastTaxDay = today;
        State.LastTaxBalance = Game1.player.Money;
    }


    private void HandleFundCommand(string[] args)
    {
        if (args.Length < 2 ||
            !int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out int amount) ||
            amount <= 0)
        {
            Log("Cú pháp: /mayor fund donate <số vàng> | /mayor fund grant <số vàng> [lý do]", LogLevel.Warn);
            return;
        }

        if (args[0].Equals("donate", StringComparison.OrdinalIgnoreCase))
        {
            int paid = Math.Min(amount, Math.Max(0, Game1.player.Money));
            if (paid <= 0)
            {
                Log("Bạn không có vàng để đóng góp.", LogLevel.Warn);
                return;
            }
            if (State.BudgetBalance > long.MaxValue - paid)
            {
                Log("Ngân sách đã đạt giới hạn lưu trữ.", LogLevel.Error);
                return;
            }
            Game1.player.Money -= paid;
            State.BudgetBalance += paid;
            AddBudgetHistory($"{Game1.Date}: +{paid:N0}g | Đóng góp từ {Game1.player.Name}");
            Log($"Đã đóng góp {paid:N0}g vào ngân sách thị trấn.", LogLevel.Info);
            return;
        }

        if (args[0].Equals("grant", StringComparison.OrdinalIgnoreCase))
        {
            if (State.BudgetBalance < amount)
            {
                Log($"Quỹ không đủ. Hiện có {State.BudgetBalance:N0}g.", LogLevel.Warn);
                return;
            }
            int room = int.MaxValue - Math.Max(0, Game1.player.Money);
            int paid = Math.Min(amount, room);
            if (paid <= 0)
            {
                Log("Ví người chơi đã đạt giới hạn vàng.", LogLevel.Warn);
                return;
            }
            State.BudgetBalance -= paid;
            Game1.player.Money += paid;
            string reason = args.Length > 2 ? string.Join(" ", args.Skip(2)) : "Trợ cấp thị trấn";
            AddBudgetHistory($"{Game1.Date}: -{paid:N0}g | Trợ cấp cho {Game1.player.Name}: {reason}");
            Game1.addHUDMessage(new HUDMessage($"Trợ cấp thị trấn: +{paid:N0}g", HUDMessage.newQuest_type));
            Log($"Đã cấp {paid:N0}g từ ngân sách thị trấn.", LogLevel.Info);
            return;
        }

        Log("Cú pháp: /mayor fund donate <số vàng> | /mayor fund grant <số vàng> [lý do]", LogLevel.Warn);
    }

    private void AddBudgetHistory(string entry)
    {
        State.BudgetHistory.Add(entry);
        if (State.BudgetHistory.Count > 30)
            State.BudgetHistory.RemoveAt(0);
    }

    private void HandleTaxCommand(string[] args)
    {
        if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            Log($"Thuế: {(State.DailyTaxEnabled ? "BẬT" : "TẮT")} | Tỷ lệ: {State.TaxRatePercent:0.##}% | Phí cố định: {State.DailyTaxFlatAmount:N0}g | Trần/ngày: {State.DailyTaxCap:N0}g", LogLevel.Info);
            Log("Thuế tính trên phần tăng vàng ròng so với mốc đầu ngày trước, cộng phí cố định; chỉ thu khi sang ngày mới.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("on", StringComparison.OrdinalIgnoreCase) && args.Length == 1)
        {
            State.DailyTaxEnabled = true;
            State.LastTaxDay = Game1.Date.TotalDays.ToString(CultureInfo.InvariantCulture);
            State.LastTaxBalance = Game1.player.Money;
            Log("Đã bật thuế. Hôm nay là ngày thiết lập mốc; lần thu đầu tiên diễn ra khi sang ngày kế tiếp.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("off", StringComparison.OrdinalIgnoreCase) && args.Length == 1)
        {
            State.DailyTaxEnabled = false;
            Log("Đã tắt thuế.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("rate", StringComparison.OrdinalIgnoreCase) && args.Length == 2 &&
            decimal.TryParse(args[1], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal rate) &&
            rate >= 0m && rate <= 100m)
        {
            State.TaxRatePercent = rate;
            Log($"Đã đặt thuế thu nhập {rate:0.##}%.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("flat", StringComparison.OrdinalIgnoreCase) && args.Length == 2 &&
            int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out int flat) && flat >= 0)
        {
            State.DailyTaxFlatAmount = flat;
            Log($"Đã đặt phí cố định {flat:N0}g/ngày.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("cap", StringComparison.OrdinalIgnoreCase) && args.Length == 2 &&
            int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out int cap) && cap >= 0)
        {
            State.DailyTaxCap = cap;
            Log($"Đã đặt trần thuế {cap:N0}g/ngày.", LogLevel.Info);
            return;
        }
        Log("Cú pháp: /mayor tax status | on | off | rate <0-100> | flat <vàng> | cap <vàng>", LogLevel.Info);
    }

    private void HandleDecreeCommand(string[] args)
    {
        if (args.Length == 0 || args[0].Equals("list", StringComparison.OrdinalIgnoreCase))
        {
            if (State.Ordinances.Count == 0)
                Log("Chưa có sắc lệnh. Dùng /mayor decree add <id> <tên>.", LogLevel.Info);
            foreach (var pair in State.Ordinances.OrderBy(p => p.Key))
                Log($"{pair.Key}: {pair.Value.Title} [{(pair.Value.Enabled ? "ĐANG BẬT" : "ĐANG TẮT")}]", LogLevel.Info);
            return;
        }
        if (args[0].Equals("add", StringComparison.OrdinalIgnoreCase) && args.Length >= 3)
        {
            string id = args[1].Trim().ToLowerInvariant();
            if (id.Length > 24 || id.Length == 0 || id.Any(ch => !char.IsLetterOrDigit(ch) && ch != '-' && ch != '_'))
            {
                Log("ID chỉ được chứa chữ, số, dấu gạch ngang hoặc gạch dưới; tối đa 24 ký tự.", LogLevel.Warn);
                return;
            }
            if (State.Ordinances.ContainsKey(id))
            {
                Log($"Sắc lệnh '{id}' đã tồn tại.", LogLevel.Warn);
                return;
            }
            string title = string.Join(" ", args.Skip(2)).Trim();
            State.Ordinances[id] = new MayorOrdinance { Title = title, Enabled = true };
            Log($"Đã tạo sắc lệnh '{title}' ({id}).", LogLevel.Info);
            if (id != "welcome")
                Log("Sắc lệnh tùy chỉnh hiện chỉ lưu hồ sơ và trạng thái, chưa tự áp dụng hiệu ứng gameplay.", LogLevel.Alert);
            return;
        }
        if (args[0].Equals("toggle", StringComparison.OrdinalIgnoreCase) && args.Length == 2)
        {
            string id = args[1].ToLowerInvariant();
            if (!State.Ordinances.TryGetValue(id, out MayorOrdinance? ordinance))
            {
                Log($"Không tìm thấy sắc lệnh '{id}'.", LogLevel.Warn);
                return;
            }
            ordinance.Enabled = !ordinance.Enabled;
            Log($"Sắc lệnh '{ordinance.Title}' hiện {(ordinance.Enabled ? "được bật" : "đã tắt")}.", LogLevel.Info);
            if (id == "welcome") Log("Sắc lệnh này điều khiển lời chào thị trưởng đầu ngày.", LogLevel.Info);
            return;
        }
        if (args[0].Equals("remove", StringComparison.OrdinalIgnoreCase) && args.Length == 2)
        {
            string id = args[1].ToLowerInvariant();
            Log(State.Ordinances.Remove(id) ? $"Đã xóa sắc lệnh '{id}'." : $"Không tìm thấy sắc lệnh '{id}'.", LogLevel.Info);
            return;
        }
        Log("Cú pháp: /mayor decree list | add <id> <tên> | toggle <id> | remove <id>. ID 'welcome' điều khiển lời chào đầu ngày.", LogLevel.Info);
    }

    private void HandleBudgetCommand(string[] args)
    {
        if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            Log($"Ngân sách thị trấn: {State.BudgetBalance:N0}g", LogLevel.Info);
            return;
        }
        if (args.Length < 2 ||
            (!args[0].Equals("add", StringComparison.OrdinalIgnoreCase) && !args[0].Equals("spend", StringComparison.OrdinalIgnoreCase)) ||
            !long.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out long amount) || amount <= 0)
        {
            Log("Cú pháp: /mayor budget | /mayor budget add <số tiền> [lý do] | /mayor budget spend <số tiền> [lý do]", LogLevel.Warn);
            return;
        }
        bool isDeposit = args[0].Equals("add", StringComparison.OrdinalIgnoreCase);
        string reason = args.Length > 2 ? string.Join(" ", args.Skip(2)) : (isDeposit ? "Khoản thu" : "Khoản chi");
        if (isDeposit)
        {
            if (State.BudgetBalance > long.MaxValue - amount)
            {
                Log("Số dư vượt giới hạn lưu trữ.", LogLevel.Error);
                return;
            }
            State.BudgetBalance += amount;
        }
        else
        {
            if (State.BudgetBalance < amount)
            {
                Log($"Ngân sách không đủ. Hiện có {State.BudgetBalance:N0}g.", LogLevel.Warn);
                return;
            }
            State.BudgetBalance -= amount;
        }
        State.BudgetHistory.Add($"{Game1.Date}: {(isDeposit ? "+" : "-")}{amount:N0}g | {reason}");
        if (State.BudgetHistory.Count > 30) State.BudgetHistory.RemoveAt(0);
        Log($"{(isDeposit ? "Đã ghi thu" : "Đã ghi chi")} {amount:N0}g. Số dư: {State.BudgetBalance:N0}g.", LogLevel.Info);
    }

    private void ShowMayorHelp()
    {
        Log("MAYOR: ABSOLUTE AUTHORITY - DANH SÁCH LỆNH", LogLevel.Info);
        Log("/mayor | /mayor status | /mayor help", LogLevel.Info);
        Log("/mayor title <chức danh> | appoint <chức vụ> <tên NPC> | dismiss <chức vụ> | officials", LogLevel.Info);
        Log("/mayor budget status | add <vàng> [lý do] | spend <vàng> [lý do]", LogLevel.Info);
        Log("/mayor fund donate <vàng> | grant <vàng> [lý do]", LogLevel.Info);
        Log("/mayor tax status | on | off | rate <0-100> | flat <vàng> | cap <vàng>", LogLevel.Info);
        Log("/mayor policy status | welfare on|off | recovery on|off", LogLevel.Info);
        Log("/mayor enchant status | on | off | now", LogLevel.Info);
        Log("/mayor decree list | add <id> <tên> | toggle <id> | remove <id>", LogLevel.Info);
        Log($"Phím mở bảng điều hành: {Config.OpenMayorMenuKey}. Tự phù phép: {(Config.EnableAutoEnchant ? "BẬT" : "TẮT")}.", LogLevel.Info);
    }

    private void OpenMenu(string text, (string Key, string Label)[] options, Action<string> onSelect)
    {
        Response[] responses = options.Select(option => new Response(option.Key, option.Label)).ToArray();
        Game1.currentLocation.createQuestionDialogue(text, responses, (farmer, answer) => onSelect(answer));
    }

    private void ShowMayorMenu()
    {
        string officials = State.Officials.Count == 0 ? "Chưa có quan chức." :
            string.Join("\n", State.Officials.OrderBy(p => p.Key).Select(pair => $"{pair.Key}: {pair.Value}"));
        OpenMenu(
            $"MAYOR: ABSOLUTE AUTHORITY 1.1.2\nThị trưởng: {State.MayorName}\nChức danh: {State.MayorTitle}\nNgân sách: {State.BudgetBalance:N0}g\nThuế: {(State.DailyTaxEnabled ? "BẬT" : "TẮT")} | {State.TaxRatePercent:0.##}%\nPhúc lợi: {(State.WelfarePolicyEnabled ? "BẬT" : "TẮT")}\nTự phù phép: {(Config.EnableAutoEnchant ? "BẬT" : "TẮT")}\n\nQUAN CHỨC\n{officials}\n\nChọn khu vực quản trị:",
            new[] { ("officials", "🏛 Quan chức"), ("economy", "💰 Kinh tế"), ("policies", "📜 Chính sách"), ("more", "Tiếp theo ➜") },
            answer =>
            {
                switch (answer)
                {
                    case "officials": ShowOfficialsMenu(); break;
                    case "economy": ShowEconomyMenu(); break;
                    case "policies": ShowPoliciesMenu(); break;
                    case "more": ShowMoreMenu(); break;
                }
            });
    }

    private void ShowMoreMenu()
    {
        OpenMenu("CÁC CƠ QUAN KHÁC\nChọn chức năng:", new[]
        {
            ("enchant", "✨ Phù phép"), ("decrees", "📃 Sắc lệnh"),
            ("title", "🎖 Chức danh"), ("back", "⬅ Quay lại")
        }, answer =>
        {
            switch (answer)
            {
                case "enchant": ShowEnchantMenu(); break;
                case "decrees": ShowDecreesMenu(); break;
                case "title":
                    State.MayorTitle = State.MayorTitle == "Thị trưởng" ? "Thị trưởng tối cao" : "Thị trưởng";
                    ShowMayorMenu();
                    break;
                case "back": ShowMayorMenu(); break;
            }
        });
    }

    private void ShowEconomyMenu()
    {
        OpenMenu($"BỘ TÀI CHÍNH\nNgân sách: {State.BudgetBalance:N0}g\nThuế: {(State.DailyTaxEnabled ? "ĐANG BẬT" : "ĐANG TẮT")}\nTỷ lệ: {State.TaxRatePercent:0.##}%\nPhí cố định: {State.DailyTaxFlatAmount:N0}g\nTrần/ngày: {State.DailyTaxCap:N0}g\n\nChọn thao tác:",
            new[] { ("tax", State.DailyTaxEnabled ? "Tắt thuế" : "Bật thuế"), ("rate5", "Thuế 5%"), ("rate10", "Thuế 10%"), ("next", "Thêm ➜") },
            answer =>
            {
                if (answer == "tax")
                {
                    State.DailyTaxEnabled = !State.DailyTaxEnabled;
                    State.LastTaxDay = Game1.Date.TotalDays.ToString(CultureInfo.InvariantCulture);
                    State.LastTaxBalance = Game1.player.Money;
                    ShowEconomyMenu();
                }
                else if (answer == "rate5" || answer == "rate10")
                {
                    State.TaxRatePercent = answer == "rate5" ? 5m : 10m;
                    ShowEconomyMenu();
                }
                else if (answer == "next") ShowEconomyMoreMenu();
            });
    }

    private void ShowEconomyMoreMenu()
    {
        OpenMenu($"NGÂN SÁCH: {State.BudgetBalance:N0}g\nChọn thao tác:", new[]
        {
            ("donate1", "Đóng góp 1.000g"), ("donate5", "Đóng góp 5.000g"),
            ("grant1", "Trợ cấp 1.000g"), ("back", "⬅ Quay lại")
        }, answer =>
        {
            switch (answer)
            {
                case "donate1": HandleFundCommand(new[] { "donate", "1000" }); break;
                case "donate5": HandleFundCommand(new[] { "donate", "5000" }); break;
                case "grant1": HandleFundCommand(new[] { "grant", "1000", "Trợ cấp từ bảng điều hành" }); break;
                case "back": ShowEconomyMenu(); return;
            }
            ShowEconomyMenu();
        });
    }

    private void ShowPoliciesMenu()
    {
        OpenMenu($"CHÍNH SÁCH THỊ TRẤN\nTrợ cấp phúc lợi: {(State.WelfarePolicyEnabled ? "BẬT" : "TẮT")} ({State.WelfareDailyPayment:N0}g/ngày)\nHồi phục buổi sáng: {(State.MorningRecoveryEnabled ? "BẬT" : "TẮT")} (+{State.MorningStaminaRecovery:0})\n\nChọn chính sách:",
            new[] { ("welfare", State.WelfarePolicyEnabled ? "Tắt phúc lợi" : "Bật phúc lợi"), ("recovery", State.MorningRecoveryEnabled ? "Tắt hồi phục" : "Bật hồi phục"), ("amount", "Mức trợ cấp"), ("back", "⬅ Trang chính") },
            answer =>
            {
                if (answer == "welfare") State.WelfarePolicyEnabled = !State.WelfarePolicyEnabled;
                else if (answer == "recovery") State.MorningRecoveryEnabled = !State.MorningRecoveryEnabled;
                else if (answer == "amount") State.WelfareDailyPayment = State.WelfareDailyPayment == 0 ? 500 : State.WelfareDailyPayment == 500 ? 1000 : 0;
                if (answer == "back") ShowMayorMenu(); else ShowPoliciesMenu();
            });
    }

    private void ShowEnchantMenu()
    {
        OpenMenu($"PHÒNG PHÙ PHÉP\nTự động phù phép: {(Config.EnableAutoEnchant ? "BẬT" : "TẮT")}\nÁp dụng cho công cụ nông trại chưa có phù phép.\n\nChọn thao tác:",
            new[] { ("toggle", Config.EnableAutoEnchant ? "Tắt tự động" : "Bật tự động"), ("now", "Phù phép ngay"), ("back", "⬅ Quay lại"), ("home", "Trang chính") },
            answer =>
            {
                if (answer == "toggle")
                {
                    Config.EnableAutoEnchant = !Config.EnableAutoEnchant;
                    Helper.WriteConfig(Config);
                    ShowEnchantMenu();
                }
                else if (answer == "now") { AutoEnchantFarmingTools(); ShowEnchantMenu(); }
                else if (answer == "back") ShowMoreMenu();
                else if (answer == "home") ShowMayorMenu();
            });
    }

    private void ShowDecreesMenu()
    {
        bool welcome = IsOrdinanceEnabled("welcome");
        OpenMenu($"SẮC LỆNH\nLời chào đầu ngày: {(welcome ? "BẬT" : "TẮT")}\nSắc lệnh này điều khiển lời chào thị trưởng đầu ngày.",
            new[] { ("toggle", welcome ? "Thu hồi sắc lệnh" : "Ban hành sắc lệnh"), ("back", "⬅ Quay lại"), ("home", "Trang chính") },
            answer =>
            {
                if (answer == "toggle")
                {
                    if (!State.Ordinances.TryGetValue("welcome", out MayorOrdinance? decree))
                        State.Ordinances["welcome"] = new MayorOrdinance { Title = "Lời chào đầu ngày", Enabled = false };
                    else decree.Enabled = !decree.Enabled;
                    ShowDecreesMenu();
                }
                else if (answer == "back") ShowMoreMenu();
                else if (answer == "home") ShowMayorMenu();
            });
    }

    private void ShowOfficialsMenu()
    {
        string roster = State.Officials.Count == 0 ? "Chưa có quan chức." :
            string.Join("\n", State.Officials.OrderBy(p => p.Key).Select(p => $"{p.Key}: {p.Value}"));
        OpenMenu($"VĂN PHÒNG THỊ TRƯỞNG\n{roster}\n\nChọn chức vụ để bổ nhiệm NPC:",
            new[] { ("deputy", "Phó thị trưởng"), ("agriculture", "Nông nghiệp"), ("mining", "Khai khoáng"), ("more", "Thêm chức vụ ➜") },
            answer =>
            {
                if (answer == "more") ShowMoreOfficialRolesMenu();
                else if (answer is "deputy" or "agriculture" or "mining") ShowOfficialNpcPicker(answer, 0);
            });
    }

    private void ShowMoreOfficialRolesMenu()
    {
        OpenMenu("CHỨC VỤ", new[] { ("fishing", "Ngư nghiệp"), ("community", "Cộng đồng"), ("back", "⬅ Quay lại"), ("home", "Trang chính") },
            answer =>
            {
                if (answer == "fishing" || answer == "community") ShowOfficialNpcPicker(answer, 0);
                else if (answer == "back") ShowOfficialsMenu();
                else if (answer == "home") ShowMayorMenu();
            });
    }

    private void ShowOfficialNpcPicker(string role, int page)
    {
        List<NPC> npcs = Utility.getAllCharacters()
            .Where(npc => npc != null && !npc.IsMonster && !npc.Name.StartsWith("???", StringComparison.Ordinal))
            .GroupBy(npc => npc.Name, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(npc => npc.displayName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
        const int pageSize = 3;
        List<NPC> shown = npcs.Skip(page * pageSize).Take(pageSize).ToList();
        var options = shown.Select((npc, index) => ($"npc{index}", npc.displayName)).ToList();
        if ((page + 1) * pageSize < npcs.Count) options.Add(("next", "Trang tiếp ➜"));
        else options.Add(("back", "⬅ Chức vụ"));
        if (options.Count < 4) options.Add(("home", "Trang chính"));
        OpenMenu($"BỔ NHIỆM: {role}\nChọn NPC giữ chức vụ (trang {page + 1}/{Math.Max(1, (int)Math.Ceiling(npcs.Count / (double)pageSize))}):", options.ToArray(),
            answer =>
            {
                if (answer == "next") { ShowOfficialNpcPicker(role, page + 1); return; }
                if (answer == "back") { ShowOfficialsMenu(); return; }
                if (answer == "home") { ShowMayorMenu(); return; }
                if (answer.StartsWith("npc", StringComparison.Ordinal) && int.TryParse(answer.Substring(3), out int index) && index >= 0 && index < shown.Count)
                {
                    OnMayorCommand("mayor", new[] { "appoint", role, shown[index].Name });
                    ShowOfficialsMenu();
                }
            });
    }

}
