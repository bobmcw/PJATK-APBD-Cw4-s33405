namespace LegacyRenewalApp;

public class DiscountBuilder(decimal baseAmmount)
{
    private decimal _base = baseAmmount;
    private ISegmentType _type = new SegmentRegular();
    private int _seatCount = 0;
    private int _yearsWithCompany = 0;
    private int _loyaltyPoints = 0;
    
    public DiscountBuilder Segment(ISegmentType type)
    {
        _type = type;
        return this;
    }

    public DiscountBuilder SeatCount(int count)
    {
        _seatCount = count;
        return this;
    }

    public DiscountBuilder YearsWithCompany(int years)
    {
        _yearsWithCompany = years;
        return this;
    }

    public DiscountBuilder LoyaltyPoints(int points)
    {
        _loyaltyPoints = points;
        return this;
    }

    public Discount build()
    {
        
        var discountAmount = _type.DiscountMultplier();
        var note = _type.Note();
        Discount d = new Discount(discountAmount, note);
        d += DiscountRepository.SeniorityDiscount(_yearsWithCompany);
        d += DiscountRepository.TeamSizeDiscount(_seatCount);

        return d;

    }
    
}