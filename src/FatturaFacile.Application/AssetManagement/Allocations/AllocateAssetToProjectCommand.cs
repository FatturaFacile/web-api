// <copyright file="AllocateAssetToProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Allocations;

/// <summary>Allocates an asset to a project with its utilization rates (Laravel "AllocateProjectAssetRequest").</summary>
public sealed record AllocateAssetToProjectCommand : ICommand<ProjectAssetAllocationDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the first day of the allocation; today when left out.</summary>
    public Optional<DateOnly?> AllocatedFrom { get; init; }

    /// <summary>Gets the last day of the allocation, not before the first.</summary>
    public Optional<DateOnly?> AllocatedTo { get; init; }

    /// <summary>Gets the hourly rate (zero or more, two decimals).</summary>
    public Optional<decimal?> HourlyRate { get; init; }

    /// <summary>Gets the daily rate (zero or more, two decimals).</summary>
    public Optional<decimal?> DailyRate { get; init; }

    /// <summary>Gets the hours used (zero or more, two decimals).</summary>
    public Optional<decimal?> UtilizedHours { get; init; }

    /// <summary>Gets the days used (zero or more, two decimals).</summary>
    public Optional<decimal?> UtilizedDays { get; init; }

    /// <summary>Gets the notes (up to 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }
}
