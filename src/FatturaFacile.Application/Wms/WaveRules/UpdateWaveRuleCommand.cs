// <copyright file="UpdateWaveRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Changes a wave rule ("PUT /api/v1/wms/wave-rules/{id}"): only the fields that are sent change.
/// </summary>
/// <param name="WaveRuleId">The rule.</param>
public sealed record UpdateWaveRuleCommand(Guid WaveRuleId) : ICommand<WaveRuleDto>, ITransactionalRequest, IWaveRuleBody
{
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
