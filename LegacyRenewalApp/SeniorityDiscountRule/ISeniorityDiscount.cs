namespace LegacyRenewalApp.SeniorityDiscountRule;

public interface ISeniorityDiscount
{
    public int MinYears();
    public decimal DiscountMultiplier();
    public string Note();
}