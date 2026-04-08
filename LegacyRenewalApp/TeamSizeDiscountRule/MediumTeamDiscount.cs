namespace LegacyRenewalApp.TeamSizeDiscountRule;

public class MediumTeamDiscount : ITeamSizeDiscount
{
    public int MinSize => 20;
    public decimal Multiplier => 0.08m;
    public string Note => "medium team discount; ";
}