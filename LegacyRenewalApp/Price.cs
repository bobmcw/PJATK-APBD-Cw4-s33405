namespace LegacyRenewalApp;

public class Price(decimal price, string note)
{
    public decimal Ammount { get; } = price;
    public string Note { get; } = note;

    public static Price operator +(Price left, Price right)
    {
        return new Price(
            left.Ammount + right.Ammount,
            left.Note + right.Note
        );
    }

    public static Price operator *(Price left, Price right)
    {
        return new Price(
            left.Ammount * right.Ammount,
            right.Note
        );
    }
}