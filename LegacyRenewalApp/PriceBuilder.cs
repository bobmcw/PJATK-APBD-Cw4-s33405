namespace LegacyRenewalApp;

public class PriceBuilder(decimal baseAmmount)
{
    private decimal _base = baseAmmount;
    private ISegmentType _type = new SegmentRegular();
    private int _seatCount = 0;
    private int _yearsWithCompany = 0;
    private int _loyaltyPoints = 0;
    
    public PriceBuilder Segment(ISegmentType type)
    {
        _type = type;
        return this;
    }

    public PriceBuilder SeatCount(int count)
    {
        _seatCount = count;
        return this;
    }

    public PriceBuilder YearsWithCompany(int years)
    {
        _yearsWithCompany = years;
        return this;
    }

    public PriceBuilder LoyaltyPoints(int points)
    {
        _loyaltyPoints = points;
        return this;
    }

    public Price build()
    {
        
        var discountMultplier = _type.DiscountMultplier();
        var note = _type.Note();
        Discount d = new Discount(discountMultplier, note);
        var discountAmount = _base;
        d += DiscountRepository.SeniorityDiscount(_yearsWithCompany);
        d += DiscountRepository.TeamSizeDiscount(_seatCount);
        int pointsToUse = 0;
        if (_loyaltyPoints > 0)
        {
            pointsToUse = _loyaltyPoints > 200 ? 200 : _loyaltyPoints;
            d.Note += $"loyalty points used: {pointsToUse}; ";
        }

        decimal subtotalAfterDiscount = _base - (discountAmount * d.Multiplier) - pointsToUse;
        
        if (subtotalAfterDiscount < 300m)
        {
            subtotalAfterDiscount = 300m;
            d.Note += "minimum discounted subtotal applied; ";
        }
        return new Price(subtotalAfterDiscount, d.Note);

    }
    
}