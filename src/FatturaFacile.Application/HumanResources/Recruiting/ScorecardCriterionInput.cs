// <copyright file="ScorecardCriterionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The score of one criterion as sent by a client.</summary>
public sealed record ScorecardCriterionInput
{
    /// <summary>Gets the criterion.</summary>
    public Optional<string?> Criterion { get; init; }

    /// <summary>Gets the score from 1 to 5.</summary>
    public Optional<int?> Score { get; init; }

    /// <summary>Gets the comment.</summary>
    public Optional<string?> Comment { get; init; }
}
