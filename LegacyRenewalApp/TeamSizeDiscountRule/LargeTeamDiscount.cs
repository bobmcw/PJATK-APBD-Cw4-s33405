namespace LegacyRenewalApp.TeamSizeDiscountRule;

public class LargeTeamDiscount : ITeamSizeDiscount
{
    public int MinSize => 50;
    public decimal Multiplier => 0.12m;
    public string Note => "large team discount; ";
}