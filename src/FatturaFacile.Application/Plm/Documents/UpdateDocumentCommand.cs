// <copyright file="UpdateDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Changes the title, category or description of a document.</summary>
public sealed record UpdateDocumentCommand : ICommand<DocumentDto>, ITransactionalRequest
{
    /// <summary>Gets the document.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the names of the sent fields that cannot be changed.</summary>
    public IReadOnlyList<string> Prohibited { get; init; } = [];
}
