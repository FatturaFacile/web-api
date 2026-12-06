// <copyright file="BidCostCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// Computes the landed cost and the total cost of ownership of a bid (Laravel "BidTotalCostCalculator").
/// </summary>
public static class BidCostCalculator
{
    private const decimal DaysPerYear = 365m;

    /// <summary>
    /// Computes the cost breakdown: landed cost = (net + shipping + insurance) with the customs duty on that value, plus the
    /// other charges; the financing cost prices the difference between the reference and the offered payment terms.
    /// </summary>
    /// <param name="bid">The bid (its lines are not read).</param>
    /// <param name="netAmount">The net amount of the quoted lines.</param>
    /// <returns>The breakdown.</returns>
    public static BidCostBreakdown Calculate(BidHeaderInput bid, decimal netAmount)
    {
        ArgumentNullException.ThrowIfNull(bid);
        var net = ScoreMath.Round(netAmount, 4);
        var shipping = ScoreMath.Round(bid.ShippingCost, 4);
        var insurance = ScoreMath.Round(bid.InsuranceCost, 4);
        var other = ScoreMath.Round(bid.OtherLandedCharges, 4);
        var dutyPercent = ScoreMath.Round(bid.CustomsDutyPercent, 4);
        var customsValue = net + shipping + insurance;
        var duty = ScoreMath.Div(ScoreMath.Mul(customsValue, dutyPercent, 6), 100m, 4);
        var landed = customsValue + duty + other;
        var dayDelta = bid.ReferencePaymentTermsDays - Math.Max(0, bid.PaymentTermsDays);
        var annualRate = ScoreMath.Div(ScoreMath.Round(bid.CostOfCapitalAnnualPercent, 4), 100m, 8);
        var financing = ScoreMath.Div(ScoreMath.Mul(ScoreMath.Mul(landed, annualRate, 8), dayDelta, 8), DaysPerYear, 4);
        return new BidCostBreakdown(net, shipping, insurance, duty, other, landed, financing, landed + financing);
    }
}
