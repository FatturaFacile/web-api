// <copyright file="ReturnEligibilityFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The windows, the fee and the amounts of a return as they were computed when it was requested.
/// </summary>
/// <param name="WithinReturnWindow">Whether the request was inside the return window.</param>
/// <param name="WithinWarrantyWindow">Whether the request was inside the warranty window.</param>
/// <param name="DaysSincePurchase">The days since the source document.</param>
/// <param name="RestockingFeeApplicable">Whether a restocking fee applies.</param>
/// <param name="RestockingFeePercent">The restocking fee percentage.</param>
/// <param name="RestockingFeeAmount">The restocking fee.</param>
/// <param name="GrossReturnAmount">The value of the returned lines.</param>
/// <param name="NetRefundableAmount">The value refunded after the fee.</param>
public sealed record ReturnEligibilityFacts(
    bool WithinReturnWindow,
    bool WithinWarrantyWindow,
    int DaysSincePurchase,
    bool RestockingFeeApplicable,
    decimal RestockingFeePercent,
    decimal RestockingFeeAmount,
    decimal GrossReturnAmount,
    decimal NetRefundableAmount);
