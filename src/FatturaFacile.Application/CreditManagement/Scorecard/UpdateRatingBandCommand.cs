// <copyright file="UpdateRatingBandCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Changes a rating band; only the fields that are sent change.</summary>
public sealed record UpdateRatingBandCommand : ICommand<RatingBandDto>, ITransactionalRequest, IRatingBandBody
{
    /// <summary>Gets the band.</summary>
    public Guid Id { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Code { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MinScore { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MaxScore { get; init; }

    /// <inheritdoc/>
    public Optional<string?> RiskLevel { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> LimitMultiplier { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> LimitCeiling { get; init; }
}
