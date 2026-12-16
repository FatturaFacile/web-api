// <copyright file="CompleteWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Completes a work order.</summary>
public sealed record CompleteWorkOrderCommand : ICommand<MaintenanceWorkOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the hours of downtime; computed from the start when zero.</summary>
    public Optional<decimal?> DowntimeHours { get; init; }

    /// <summary>Gets the labour cost.</summary>
    public Optional<decimal?> LaborCost { get; init; }

    /// <summary>Gets the cost of parts not issued from stock, added to the issued ones.</summary>
    public Optional<decimal?> PartsCost { get; init; }

    /// <summary>Gets the cost of external services.</summary>
    public Optional<decimal?> ExternalServiceCost { get; init; }

    /// <summary>Gets a value indicating whether the cost raises the asset value.</summary>
    public Optional<bool?> CapitalizeAsUpgrade { get; init; }

    /// <summary>Gets the condition after the work (default good).</summary>
    public Optional<string?> ConditionAfterMaintenance { get; init; }

    /// <summary>Gets the meter reading.</summary>
    public Optional<decimal?> MeterReading { get; init; }

    /// <summary>Gets the resolution.</summary>
    public Optional<string?> ResolutionNotes { get; init; }

    /// <summary>Gets the parts noted by hand.</summary>
    public Optional<IReadOnlyList<ConsumedPartLine>?> PartsConsumed { get; init; }
}
