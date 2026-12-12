// <copyright file="UpdateSlottingRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Changes a slotting rule ("PUT /api/v1/wms/slotting-rules/{id}"): only the fields that are sent change.
/// </summary>
/// <param name="SlottingRuleId">The rule.</param>
public sealed record UpdateSlottingRuleCommand(Guid SlottingRuleId) : ICommand<SlottingRuleDto>, ITransactionalRequest, ISlottingRuleBody
{
    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> AbcClass { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MinVelocity { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MaxVelocity { get; init; }

    /// <inheritdoc/>
    public Optional<string?> TargetBinType { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> TargetZoneId { get; init; }

    /// <inheritdoc/>
    public Optional<int?> Priority { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
