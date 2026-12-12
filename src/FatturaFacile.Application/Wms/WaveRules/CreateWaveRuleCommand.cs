// <copyright file="CreateWaveRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Creates a wave rule ("POST /api/v1/wms/wave-rules").
/// </summary>
public sealed record CreateWaveRuleCommand : ICommand<WaveRuleDto>, ITransactionalRequest, IWaveRuleBody
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<int?> MinPriority { get; init; }

    /// <inheritdoc/>
    public Optional<int?> DueWithinHours { get; init; }

    /// <inheritdoc/>
    public Optional<string?> ReferencePrefix { get; init; }

    /// <inheritdoc/>
    public Optional<int?> MinTasks { get; init; }

    /// <inheritdoc/>
    public Optional<int?> MaxTasks { get; init; }

    /// <inheritdoc/>
    public Optional<int?> Priority { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
