namespace LegacyRenewalApp;

public class Price(decimal price, string note)
{
    public decimal Ammount { get; } = price;
    public string Note { get; } = note;
}