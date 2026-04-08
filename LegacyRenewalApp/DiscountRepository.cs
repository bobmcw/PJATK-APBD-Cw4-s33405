using System.Collections.Generic;
using System.Linq;
using LegacyRenewalApp.SeniorityDiscountRule;

namespace LegacyRenewalApp;

public static class DiscountRepository
{
    private static List<ISeniorityDiscount> _seniorityDiscountList =
    [
        new LongTermDiscount(),
        new ShortTermDiscount()
    ];

    public static Discount SeniorityDiscount(int years)
    {
        var seniorityDiscount = _seniorityDiscountList.Where(s => years >= s.MinYears())
            .OrderByDescending(s => s.DiscountMultiplier()).First();
        return new Discount(seniorityDiscount.DiscountMultiplier(), seniorityDiscount.Note());
    }
}