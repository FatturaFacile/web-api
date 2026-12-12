// <copyright file="CreateSlottingRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Creates a slotting rule ("POST /api/v1/wms/slotting-rules").
/// </summary>
public sealed record CreateSlottingRuleCommand : ICommand<SlottingRuleDto>, ITransactionalRequest, ISlottingRuleBody
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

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
