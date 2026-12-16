// <copyright file="ProjectAssetAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Allocations;

/// <summary>The allocation of an asset to a project (Laravel "ProjectAssetAllocationResource").</summary>
public sealed record ProjectAssetAllocationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the first day of the allocation.</summary>
    public DateOnly AllocatedFrom { get; init; }

    /// <summary>Gets the last day of the allocation.</summary>
    public DateOnly? AllocatedTo { get; init; }

    /// <summary>Gets the hourly rate, with two decimals.</summary>
    public string? HourlyRate { get; init; }

    /// <summary>Gets the daily rate, with two decimals.</summary>
    public string? DailyRate { get; init; }

    /// <summary>Gets the hours used, with two decimals.</summary>
    public string? UtilizedHours { get; init; }

    /// <summary>Gets the days used, with two decimals.</summary>
    public string? UtilizedDays { get; init; }

    /// <summary>Gets the cost attributed to the project, with two decimals.</summary>
    public string? AttributedCost { get; init; }

    /// <summary>Gets the status: active or released.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
