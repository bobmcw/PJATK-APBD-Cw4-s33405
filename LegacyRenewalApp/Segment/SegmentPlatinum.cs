namespace LegacyRenewalApp;

public class SegmentPlatinum : ISegmentType
{
    public decimal DiscountMultplier()
    {
        return 0.15m;
    }

    public string Note()
    {
        return "platinum discount; ";
    }
}