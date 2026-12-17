// <copyright file="CreateDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Creates a technical document with its first file.</summary>
public sealed record CreateDocumentCommand : ICommand<DocumentDto>, ITransactionalRequest
{
    /// <summary>Gets the item.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the revision.</summary>
    public Optional<Guid?> RevisionId { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the note of the first version.</summary>
    public Optional<string?> ChangeNote { get; init; }

    /// <summary>Gets the file.</summary>
    public DocumentFile? File { get; init; }
}
