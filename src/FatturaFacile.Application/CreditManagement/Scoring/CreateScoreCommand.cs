// <copyright file="CreateScoreCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Scores a customer today and keeps the result in the score history.</summary>
public sealed record CreateScoreCommand : ICommand<ScoreDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the 0-100 value per factor code of a manual factor.</summary>
    public Optional<IReadOnlyDictionary<string, decimal>?> ManualInputs { get; init; }

    /// <summary>Gets the notes of the analyst.</summary>
    public Optional<string?> Notes { get; init; }
}
