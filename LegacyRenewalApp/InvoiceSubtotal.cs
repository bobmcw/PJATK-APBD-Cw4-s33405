namespace LegacyRenewalApp;

public class InvoiceSubtotal
{
    public decimal SupportFee { get; set; }
    public decimal PaymentFee { get; set; }
    public decimal Tax { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public string Notes { get; set; }
}