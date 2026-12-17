// <copyright file="RecordSpcSampleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Records a subgroup of measurements.</summary>
public sealed record RecordSpcSampleCommand : ICommand<SpcSampleDto>, ITransactionalRequest
{
    /// <summary>Gets the characteristic.</summary>
    public Guid CharacteristicId { get; init; }

    /// <summary>Gets the measurements.</summary>
    public Optional<IReadOnlyList<decimal>?> Measurements { get; init; }

    /// <summary>Gets when the subgroup was measured.</summary>
    public Optional<DateTime?> SampledAt { get; init; }

    /// <summary>Gets the lot.</summary>
    public Optional<string?> Lot { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Optional<Guid?> InstrumentId { get; init; }
}
