namespace LegacyRenewalApp;

public class SegmentGold : ISegmentType
{
    public decimal DiscountMultplier()
    {
        return 0.10m;
    }

    public string Note()
    {
        return "gold discount; ";

    }
}