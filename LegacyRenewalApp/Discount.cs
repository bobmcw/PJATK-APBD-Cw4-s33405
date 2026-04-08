namespace LegacyRenewalApp;

public class Discount(decimal multiplier, string note)
{
    public decimal Multiplier { get; set; } = multiplier;
    public string Note { get; set; } = note;
}