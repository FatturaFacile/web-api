// <copyright file="UpdatePickingWaveRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Changes a picking wave rule ("PUT /api/v1/wms/picking/wave-rules/{id}"): only the fields that are sent change.
/// </summary>
/// <param name="RuleId">The rule.</param>
public sealed record UpdatePickingWaveRuleCommand(Guid RuleId) : ICommand<PickingWaveRuleDto>, ITransactionalRequest, IPickingWaveRuleBody
{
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
