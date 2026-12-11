// <copyright file="PerformanceObligationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A performance obligation of a revenue contract, with its monthly slices.
/// </summary>
/// <param name="Id">The obligation.</param>
/// <param name="PobCode">The code.</param>
/// <param name="Description">The description.</param>
/// <param name="RecognitionMethod">The recognition method.</param>
/// <param name="SourceDocumentType">The kind of document.</param>
/// <param name="SourceDocumentId">The document.</param>
/// <param name="AllocatedTransactionPrice">The transaction price allocated.</param>
/// <param name="RecognizedRevenueToDate">The revenue recognized so far.</param>
/// <param name="DeferredRevenueBalance">The revenue still deferred.</param>
/// <param name="StartDate">The first day of the service.</param>
/// <param name="EndDate">The last day of the service.</param>
/// <param name="Status">The status.</param>
/// <param name="Schedules">The monthly slices.</param>
public sealed record PerformanceObligationDto(
    Guid Id,
    string PobCode,
    string Description,
    string RecognitionMethod,
    string SourceDocumentType,
    Guid SourceDocumentId,
    decimal AllocatedTransactionPrice,
    decimal RecognizedRevenueToDate,
    decimal DeferredRevenueBalance,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    IReadOnlyList<RevenueScheduleDto> Schedules)
{
    /// <summary>Presents an obligation.</summary>
    /// <param name="obligation">The obligation.</param>
    /// <param name="slices">Its slices.</param>
    /// <returns>The DTO.</returns>
    public static PerformanceObligationDto From(PerformanceObligation obligation, IReadOnlyList<RevenueSchedule> slices)
    {
        ArgumentNullException.ThrowIfNull(obligation);
        ArgumentNullException.ThrowIfNull(slices);
        return new PerformanceObligationDto(
            obligation.Id,
            obligation.PobCode,
            obligation.Description,
            obligation.RecognitionMethod,
            obligation.SourceDocumentType,
            obligation.SourceDocumentId,
            obligation.AllocatedTransactionPrice,
            obligation.RecognizedRevenueToDate,
            obligation.DeferredRevenueBalance,
            obligation.StartDate,
            obligation.EndDate,
            obligation.Status,
            [.. slices.OrderBy(s => s.PeriodDate).ThenBy(s => s.Id).Select(RevenueScheduleDto.From)]);
    }
}
