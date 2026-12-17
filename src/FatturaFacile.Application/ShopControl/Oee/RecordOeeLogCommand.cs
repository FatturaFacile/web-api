// <copyright file="RecordOeeLogCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>Records a production execution log.</summary>
public sealed record RecordOeeLogCommand : ICommand<ProductionOeeLogDto>, ITransactionalRequest
{
    /// <summary>Gets the work center.</summary>
    public Optional<Guid?> WorkCenterId { get; init; }

    /// <summary>Gets the machine.</summary>
    public Optional<Guid?> MachineCenterId { get; init; }

    /// <summary>Gets the source, manual by default.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the start.</summary>
    public Optional<DateTime?> PeriodStart { get; init; }

    /// <summary>Gets the end.</summary>
    public Optional<DateTime?> PeriodEnd { get; init; }

    /// <summary>Gets the planned downtime.</summary>
    public Optional<decimal?> PlannedDowntimeMinutes { get; init; }

    /// <summary>Gets the unplanned downtime.</summary>
    public Optional<decimal?> UnplannedDowntimeMinutes { get; init; }

    /// <summary>Gets the loss category.</summary>
    public Optional<string?> LossCategory { get; init; }

    /// <summary>Gets the good units.</summary>
    public Optional<decimal?> GoodUnits { get; init; }

    /// <summary>Gets the scrapped units.</summary>
    public Optional<decimal?> ScrapUnits { get; init; }

    /// <summary>Gets the reworked units.</summary>
    public Optional<decimal?> ReworkUnits { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
