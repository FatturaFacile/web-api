// <copyright file="CmmsAssetSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>The maintenance summary of an asset and everything below it.</summary>
public sealed record CmmsAssetSummaryDto
{
    /// <summary>Gets the open work orders.</summary>
    public int OpenWorkOrders { get; init; }

    /// <summary>Gets the cost of every order that is not cancelled.</summary>
    public decimal TotalMaintenanceCost { get; init; }

    /// <summary>Gets the availability.</summary>
    public decimal AvailabilityPercentage { get; init; }

    /// <summary>Gets the mean time between failures.</summary>
    public decimal? MtbfHours { get; init; }

    /// <summary>Gets the mean time to restore.</summary>
    public decimal? MttrHours { get; init; }

    /// <summary>Gets the number of failures.</summary>
    public int FailuresCount { get; init; }

    /// <summary>Gets the downtime.</summary>
    public int DowntimeMinutes { get; init; }

    /// <summary>Gets the direct children.</summary>
    public int ChildrenCount { get; init; }

    /// <summary>Gets the path to the asset.</summary>
    public IReadOnlyList<CmmsBreadcrumbDto> Breadcrumb { get; init; } = [];
}
