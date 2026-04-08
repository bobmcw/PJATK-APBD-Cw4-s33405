namespace LegacyRenewalApp.SeniorityDiscountRule;

public class ShortTermDiscount : ISeniorityDiscount
{
    public int MinYears()
    {
        return 3;
    }

    public decimal DiscountMultiplier()
    {
        return 0.03m;
    }

    public string Note()
    {
        return "basic loyalty discount; ";
    }
}