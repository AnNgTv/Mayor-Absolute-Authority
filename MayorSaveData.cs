namespace MayorAbsoluteAuthority;

public sealed class MayorSaveData
{
    public string MayorName { get; set; } = "";
    public string MayorTitle { get; set; } = "Thị trưởng";
    public Dictionary<string, string> Officials { get; set; } = new();
    public long BudgetBalance { get; set; }
    public List<string> BudgetHistory { get; set; } = new();
    public Dictionary<string, MayorOrdinance> Ordinances { get; set; } = new();
}

public sealed class MayorOrdinance
{
    public string Title { get; set; } = "";
    public bool Enabled { get; set; } = true;
}
