// <copyright file="CreatePickingWaveRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Creates a picking wave rule ("POST /api/v1/wms/picking/wave-rules").
/// </summary>
public sealed record CreatePickingWaveRuleCommand : ICommand<PickingWaveRuleDto>, ITransactionalRequest, IPickingWaveRuleBody
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Code { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<int?> Priority { get; init; }

    /// <inheritdoc/>
    public Optional<IReadOnlyList<string>?> CarrierIds { get; init; }

    /// <inheritdoc/>
    public Optional<string?> CutoffTime { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DeliveryPriority { get; init; }

    /// <inheritdoc/>
    public Optional<string?> ShippingZone { get; init; }

    /// <inheritdoc/>
    public Optional<IReadOnlyList<string>?> CountryCodes { get; init; }

    /// <inheritdoc/>
    public Optional<IReadOnlyList<string>?> PostalCodePrefixes { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> SingleLineOnly { get; init; }

    /// <inheritdoc/>
    public Optional<int?> MaxOrdersPerWave { get; init; }

    /// <inheritdoc/>
    public Optional<int?> MaxLinesPerWave { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MaxTotalWeightKg { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DefaultPickingStrategy { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> AutoRelease { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
