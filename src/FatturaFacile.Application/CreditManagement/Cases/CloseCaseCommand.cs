// <copyright file="CloseCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>
/// Closes a case as resolved (only when nothing is outstanding) or written off (reserved to the approvers). A case with an open
/// dispute cannot be closed.
/// </summary>
public sealed record CloseCaseCommand : ICommand<CollectionCaseDto>, ITransactionalRequest
{
    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the outcome: resolved or written_off.</summary>
    public Optional<string?> Outcome { get; init; }

    /// <summary>Gets the note added to the notes of the case.</summary>
    public Optional<string?> Note { get; init; }
}
