// <copyright file="ReturnEligibilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// The result of the eligibility check of a return (Laravel "ReturnEligibilityService::evaluate").
/// </summary>
/// <param name="Eligible">Whether the return is inside the window of its reason.</param>
/// <param name="WithinReturnWindow">Whether the request is inside the return window.</param>
/// <param name="WithinWarrantyWindow">Whether the request is inside the warranty window.</param>
/// <param name="ReturnWindowDays">The days of the return window.</param>
/// <param name="WarrantyWindowDays">The days of the warranty window.</param>
/// <param name="DaysSincePurchase">The days since the source document.</param>
/// <param name="SourceDate">The date of the source document.</param>
/// <param name="IsDefectReason">Whether the reason is a defect.</param>
/// <param name="RestockingFeeApplicable">Whether a restocking fee applies.</param>
/// <param name="RestockingFeePercent">The restocking fee percentage.</param>
/// <param name="RestockingFeeAmount">The restocking fee.</param>
/// <param name="GrossReturnAmount">The value of the returned lines.</param>
/// <param name="NetRefundableAmount">The value refunded after the fee.</param>
/// <param name="Lines">The priced lines.</param>
public sealed record ReturnEligibilityDto(
    bool Eligible,
    bool WithinReturnWindow,
    bool WithinWarrantyWindow,
    int ReturnWindowDays,
    int WarrantyWindowDays,
    int DaysSincePurchase,
    DateOnly SourceDate,
    bool IsDefectReason,
    bool RestockingFeeApplicable,
    decimal RestockingFeePercent,
    decimal RestockingFeeAmount,
    decimal GrossReturnAmount,
    decimal NetRefundableAmount,
    IReadOnlyList<ReturnEligibilityLineDto> Lines);
