namespace LegacyRenewalApp;

public class PriceBuilder(decimal baseAmmount)
{
    private decimal _base = baseAmmount;
    private ISegmentType _type = new SegmentRegular();
    private int _seatCount = 0;
    private int _yearsWithCompany = 0;
    private int _loyaltyPoints = 0;
    private string _supportCode = string.Empty;
    private string _paymentName = string.Empty;
    private string _countryName = string.Empty;
    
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

    public PriceBuilder SupportPlan(string code)
    {
        _supportCode = code;
        return this;
    }

    public PriceBuilder PaymentType(string name)
    {
        _paymentName = name;
        return this;
    }

    public PriceBuilder Country(string name)
    {
        _countryName = name;
        return this;
    }

    public InvoiceSubtotal build()
    {
        
        var discountMultplier = _type.DiscountMultplier();
        var note = _type.Note();
        var subtotal = new InvoiceSubtotal();
        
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

        var priceAfterDiscounts = new Price(subtotalAfterDiscount, d.Note);
        
        var supportFee = FeeRepository.SupportPrice(_supportCode);
        priceAfterDiscounts += supportFee;
        
        var paymentFee = priceAfterDiscounts * FeeRepository.PaymentFee(_paymentName);
        priceAfterDiscounts += paymentFee;
            
        var tax = priceAfterDiscounts * FeeRepository.CountryTaxRate(_countryName);
        priceAfterDiscounts += tax;

        if (priceAfterDiscounts.Ammount < 500m)
        {
            priceAfterDiscounts = new Price(500m, priceAfterDiscounts.Note + "minumum invoice ammount applied; ");
        }
        
        subtotal.BaseAmount = _base;
        subtotal.DiscountAmount = discountAmount * d.Multiplier - pointsToUse;
        subtotal.SupportFee = supportFee.Ammount;
        subtotal.SupportFee = paymentFee.Ammount;
        subtotal.Tax = tax.Ammount;
        subtotal.Total = priceAfterDiscounts.Ammount;
        subtotal.Notes = priceAfterDiscounts.Note;
        return subtotal;

    }
    
}