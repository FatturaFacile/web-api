// <copyright file="MpsBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>A cell of the matrix.</summary>
public sealed record MpsBucketDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the item schedule.</summary>
    public Guid ScheduleId { get; init; }

    /// <summary>Gets the position.</summary>
    public int BucketIndex { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the working days.</summary>
    public int WorkingDaysCount { get; init; }

    /// <summary>Gets the zone.</summary>
    public string TimeFenceZone { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the receipt is frozen.</summary>
    public bool IsFrozen { get; init; }

    /// <summary>Gets a value indicating whether the bucket is locked.</summary>
    public bool IsManuallyLocked { get; init; }

    /// <summary>Gets the forecast.</summary>
    public decimal ForecastDemandQty { get; init; }

    /// <summary>Gets a value indicating whether the forecast was typed.</summary>
    public bool ForecastIsManual { get; init; }

    /// <summary>Gets the confirmed orders.</summary>
    public decimal FirmSalesOrderQty { get; init; }

    /// <summary>Gets the consumed forecast.</summary>
    public decimal ConsumedForecastQty { get; init; }

    /// <summary>Gets the net demand.</summary>
    public decimal NetDemandQty { get; init; }

    /// <summary>Gets the suggested receipt.</summary>
    public decimal SuggestedMpsReceiptQty { get; init; }

    /// <summary>Gets the confirmed receipt.</summary>
    public decimal? ConfirmedMpsReceiptQty { get; init; }

    /// <summary>Gets a value indicating whether the receipt was typed.</summary>
    public bool ConfirmedIsManual { get; init; }

    /// <summary>Gets the projected available balance.</summary>
    public decimal ProjectedAvailableBalancePab { get; init; }

    /// <summary>Gets the available to promise.</summary>
    public decimal? AvailableToPromiseAtp { get; init; }

    /// <summary>Gets the override note.</summary>
    public string? OverrideReason { get; init; }

    /// <summary>Gets the release time.</summary>
    public DateTime? ReleasedAt { get; init; }
}
