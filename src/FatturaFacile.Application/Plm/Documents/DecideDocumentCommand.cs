// <copyright file="DecideDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Approves or rejects a document in review.</summary>
public sealed record DecideDocumentCommand : ICommand<DocumentDto>, ITransactionalRequest
{
    /// <summary>Gets the document.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the decision: approve or reject.</summary>
    public Optional<string?> Decision { get; init; }

    /// <summary>Gets the comment, required to reject.</summary>
    public Optional<string?> Comment { get; init; }
}
