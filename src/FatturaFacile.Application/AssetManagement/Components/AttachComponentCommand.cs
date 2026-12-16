// <copyright file="AttachComponentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>Adds a component to an asset (Laravel "AttachComponentRequest").</summary>
public sealed record AttachComponentCommand : ICommand<AssetComponentDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name (up to 150 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the code (up to 60 characters); CMP-XXXXXX when left out.</summary>
    public Optional<string?> ComponentCode { get; init; }

    /// <summary>Gets the asset record of the component.</summary>
    public Optional<Guid?> ComponentAssetId { get; init; }

    /// <summary>Gets the serial number (up to 100 characters).</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the cost allocated to the component (zero or more, two decimals).</summary>
    public Optional<decimal?> CostAllocation { get; init; }

    /// <summary>Gets the useful life in months (1 to 1200); the life of the asset when left out.</summary>
    public Optional<int?> UsefulLifeMonths { get; init; }

    /// <summary>Gets the condition: new, excellent, good, fair, poor or damaged.</summary>
    public Optional<string?> Condition { get; init; }

    /// <summary>Gets the installation date; today when left out.</summary>
    public Optional<DateOnly?> InstalledDate { get; init; }
}
