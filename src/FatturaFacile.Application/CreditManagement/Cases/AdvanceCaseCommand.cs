// <copyright file="AdvanceCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>
/// Runs the next step of the dunning strategy of a case: it must be due, and the case must have no open dispute and no pending
/// promise to pay. The step is recorded as an action with its fee.
/// </summary>
public sealed record AdvanceCaseCommand : ICommand<CollectionCaseDto>, ITransactionalRequest
{
    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the outcome of the step.</summary>
    public Optional<string?> Outcome { get; init; }
}
