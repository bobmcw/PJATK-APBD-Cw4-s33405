using System;
using System.Collections.Generic;

namespace LegacyRenewalApp;

public static class FeeRepository
{
    private static readonly string _supportNote = "premium support included; ";
    private static Dictionary<string, Price> _supportFeeDictionary = new()
    {
        { "START", new Price(250m, _supportNote) },
        {"PRO", new Price(400m, _supportNote)},
        {"ENTERPRISE", new Price(700m, _supportNote)}
    };

    private static readonly Dictionary<string, Price> _paymentFeeDiscionary = new()
    {
        { "CARD", new Price(0.02m, "card payment fee; ") },
        { "BANK_TRANSFER", new Price(0.01m, "bank transfer fee; ") },
        { "PAYPAL", new Price(0.035m, "paypal fee; ") },
        { "INVOICE", new Price(0m, "invoice payment; ") }
    };

    private static readonly Dictionary<string, Price> _CountryTaxRateDictionary = new()
    {
        { "POLAND", new Price(0.23m, "") },
        { "Germany", new Price(0.19m, "") },
        { "Czech Republic", new Price(0.21m, "") },
        { "Norway", new Price(0.25m, "") },
    };

    public static Price SupportPrice(string code)
    {
        if (code == string.Empty)
        {
            return new Price(0, "");
        }
        if (_supportFeeDictionary.TryGetValue(code, out var value))
        {
            return value;
        }

        throw new ArgumentException("invalid support code");
    }

    public static Price PaymentFee(string name)
    {
        if (_paymentFeeDiscionary.TryGetValue(name, out var value))
        {
            return value;
        }
        throw new ArgumentException("Unsupported payment method");
    }

    public static Price CountryTaxRate(string countryName)
    {
        if (_CountryTaxRateDictionary.TryGetValue(countryName, out var value))
        {
            return value;
        }
        throw new ArgumentException("Unsupported payment method");
    }
}