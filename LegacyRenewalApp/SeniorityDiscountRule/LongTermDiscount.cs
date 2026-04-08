namespace LegacyRenewalApp.SeniorityDiscountRule;

public class LongTermDiscount : ISeniorityDiscount
{
    public int MinYears()
    {
        return 5;
    }

    public decimal DiscountMultiplier()
    {
        return 0.07m;
    }

    public string Note()
    {
        return "long-term loyalty discount; ";
    }
}