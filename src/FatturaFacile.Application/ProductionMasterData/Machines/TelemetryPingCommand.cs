// <copyright file="TelemetryPingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Records a telemetry ping and, with a period, its production counters.</summary>
public sealed record TelemetryPingCommand : ICommand<MachineDto>, ITransactionalRequest
{
    /// <summary>Gets the machine.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the endpoint key of the machine.</summary>
    public Optional<string?> TelemetryEndpointKey { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the time of the ping.</summary>
    public Optional<DateTime?> RecordedAt { get; init; }

    /// <summary>Gets the start of the counted period.</summary>
    public Optional<DateTime?> PeriodStart { get; init; }

    /// <summary>Gets the end of the counted period.</summary>
    public Optional<DateTime?> PeriodEnd { get; init; }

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
}
