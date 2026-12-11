// <copyright file="ReturnEligibilityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// The arithmetic of the eligibility of a return (Laravel "ReturnEligibilityService"): the age of the sale, the windows, the
/// reasons that never pay a restocking fee and the fee.
/// </summary>
public static class ReturnEligibilityCalculator
{
    /// <summary>Gets the reason codes that are a defect when the company has no reason code of that name.</summary>
    public static IReadOnlyList<string> DefectReasonCodes { get; } = ["defective", "damaged_in_transit", "doa", "warranty_defect"];

    /// <summary>Gets the reason codes that never pay a restocking fee.</summary>
    public static IReadOnlyList<string> ZeroFeeReasonCodes { get; } = ["defective", "damaged_in_transit", "wrong_item", "wrong_shipment", "doa", "warranty_defect"];

    /// <summary>
    /// Rounds an amount to cents, away from zero.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Cents(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Rounds a price or a quantity to four decimals, away from zero.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Fourth(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Counts the days from the source document to the request; a request before the document counts zero.
    /// </summary>
    /// <param name="sourceDate">The date of the document.</param>
    /// <param name="requestedOn">The day of the request.</param>
    /// <returns>The days.</returns>
    public static int DaysSince(DateOnly sourceDate, DateOnly requestedOn) => Math.Max(0, requestedOn.DayNumber - sourceDate.DayNumber);

    /// <summary>
    /// Determines whether the reason pays no restocking fee.
    /// </summary>
    /// <param name="reasonCode">The reason code.</param>
    /// <param name="isDefect">Whether the reason is a defect.</param>
    /// <returns><see langword="true"/> for a reason without a fee.</returns>
    public static bool IsZeroFee(string reasonCode, bool isDefect) => isDefect || ZeroFeeReasonCodes.Contains(reasonCode, StringComparer.Ordinal);

    /// <summary>
    /// Computes the restocking fee of a return.
    /// </summary>
    /// <param name="gross">The value of the returned lines.</param>
    /// <param name="zeroFee">Whether the reason pays no fee.</param>
    /// <param name="percent">The percentage.</param>
    /// <returns>Whether a fee applies, its percentage, its amount and the value refunded.</returns>
    public static (bool Applicable, decimal Percent, decimal Amount, decimal Net) Fee(decimal gross, bool zeroFee, decimal percent)
    {
        var applicable = !zeroFee && gross > 0;
        var rate = applicable ? Cents(percent) : 0m;
        var amount = applicable ? Cents(gross * rate / 100m) : 0m;
        return (applicable, rate, amount, Cents(Math.Max(0m, gross - amount)));
    }
}
