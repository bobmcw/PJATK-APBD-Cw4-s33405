namespace LegacyRenewalApp;

public class SegmentEducational : ISegmentType
{
    public decimal DiscountMultplier()
    {
        return 0.20m;
    }

    public string Note()
    {
        return "educational discount; ";
    }
}