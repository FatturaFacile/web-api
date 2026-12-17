// <copyright file="AddDocumentVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Uploads a new file of a document.</summary>
public sealed record AddDocumentVersionCommand : ICommand<DocumentDto>, ITransactionalRequest
{
    /// <summary>Gets the document.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> ChangeNote { get; init; }

    /// <summary>Gets the file.</summary>
    public DocumentFile? File { get; init; }
}
