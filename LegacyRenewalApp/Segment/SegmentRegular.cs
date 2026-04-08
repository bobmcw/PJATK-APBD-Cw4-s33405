namespace LegacyRenewalApp;

public class SegmentRegular : ISegmentType
{
    public string Note()
    {
        return "";
    }

    decimal ISegmentType.DiscountMultplier()
    {
        return 0m;
    }
}