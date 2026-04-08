using System.Collections.Generic;
using System.Linq;
using LegacyRenewalApp.SeniorityDiscountRule;
using LegacyRenewalApp.TeamSizeDiscountRule;

namespace LegacyRenewalApp;

public static class DiscountRepository
{
    private static List<ISeniorityDiscount> _seniorityDiscountList =
    [
        new LongTermDiscount(),
        new ShortTermDiscount()
    ];

    private static List<ITeamSizeDiscount> _teamSizeDiscountList =
    [
        new LargeTeamDiscount(),
        new MediumTeamDiscount(),
        new SmallTeamDiscount()
    ];

    public static Discount SeniorityDiscount(int years)
    {
        var seniorityDiscount = _seniorityDiscountList.Where(s => years >= s.MinYears())
            .OrderByDescending(s => s.DiscountMultiplier()).First();
        return new Discount(seniorityDiscount.DiscountMultiplier(), seniorityDiscount.Note());
    }

    public static Discount TeamSizeDiscount(int size)
    {
        var teamSizeDiscount = _teamSizeDiscountList.Where(s => size >= s.MinSize)
            .OrderByDescending(s => s.Multiplier).First();
        return new Discount(teamSizeDiscount.Multiplier, teamSizeDiscount.Note);
    }
}