// <copyright file="CreateRatingBandCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Adds a rating band.</summary>
public sealed record CreateRatingBandCommand : ICommand<RatingBandDto>, ITransactionalRequest, IRatingBandBody
{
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
