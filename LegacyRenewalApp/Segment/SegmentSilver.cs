namespace LegacyRenewalApp;

public class SegmentSilver : ISegmentType
{
    public decimal DiscountMultplier()
    {
        return 0.05m;
    }

    public string Note()
    {
        return "silver discount; ";

    }
}