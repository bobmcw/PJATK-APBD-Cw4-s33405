namespace LegacyRenewalApp.TeamSizeDiscountRule;

public interface ITeamSizeDiscount
{
    public int MinSize { get; }
    public decimal Multiplier { get; }
    public string Note { get; }
}