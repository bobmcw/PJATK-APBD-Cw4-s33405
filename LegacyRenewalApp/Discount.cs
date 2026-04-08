namespace LegacyRenewalApp;

public class Discount(decimal multiplier, string note)
{
    public decimal Multiplier { get; set; } = multiplier;
    public string Note { get; set; } = note;

    public static Discount operator +(Discount left, Discount right)
    {
        return new Discount(
            left.Multiplier + right.Multiplier,
            left.Note + right.Note
        );
    }
}