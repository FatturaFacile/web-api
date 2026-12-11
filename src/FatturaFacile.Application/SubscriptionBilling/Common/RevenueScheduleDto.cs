// <copyright file="RevenueScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A monthly revenue slice of a performance obligation.
/// </summary>
/// <param name="Id">The slice.</param>
/// <param name="PerformanceObligationId">The obligation.</param>
/// <param name="PeriodDate">The last day of the month.</param>
/// <param name="ScheduledAmount">The amount of the slice.</param>
/// <param name="RecognizedAmount">The amount recognized.</param>
/// <param name="IsRecognized">Whether the slice is recognized.</param>
/// <param name="RecognizedAt">When it was recognized.</param>
/// <param name="JournalEntryId">The ledger entry.</param>
public sealed record RevenueScheduleDto(Guid Id, Guid PerformanceObligationId, DateOnly PeriodDate, decimal ScheduledAmount, decimal RecognizedAmount, bool IsRecognized, DateTime? RecognizedAt, Guid? JournalEntryId)
{
    /// <summary>Presents a slice.</summary>
    /// <param name="slice">The slice.</param>
    /// <returns>The DTO.</returns>
    public static RevenueScheduleDto From(RevenueSchedule slice)
    {
        ArgumentNullException.ThrowIfNull(slice);
        return new RevenueScheduleDto(slice.Id, slice.PerformanceObligationId, slice.PeriodDate, slice.ScheduledAmount, slice.RecognizedAmount, slice.IsRecognized, slice.RecognizedAt, slice.JournalEntryId);
    }
}
