namespace LegacyRenewalApp.TeamSizeDiscountRule;

public class SmallTeamDiscount : ITeamSizeDiscount
{
    public int MinSize => 10;
    public decimal Multiplier => 0.04m;
    public string Note => "small team discount; ";
}