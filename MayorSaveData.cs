namespace MayorAbsoluteAuthority;

public sealed class MayorSaveData
{
    public string MayorName { get; set; } = "";
    public string MayorTitle { get; set; } = "Thị trưởng";
    public Dictionary<string, string> Officials { get; set; } = new();
    public long BudgetBalance { get; set; }
    public List<string> BudgetHistory { get; set; } = new();
    public Dictionary<string, MayorOrdinance> Ordinances { get; set; } = new();
    public bool DailyTaxEnabled { get; set; }
    public decimal TaxRatePercent { get; set; } = 5m;
    public int DailyTaxFlatAmount { get; set; }
    public int DailyTaxCap { get; set; } = 5000;
    public string LastTaxDay { get; set; } = "";
    public int LastTaxBalance { get; set; }
}

public sealed class MayorOrdinance
{
    public string Title { get; set; } = "";
    public bool Enabled { get; set; } = true;
}
