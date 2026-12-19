// <copyright file="UpdateDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Changes the title, the status or the classification of a document; only the fields sent change.</summary>
/// <param name="Id">The document.</param>
/// <param name="Title">The new title.</param>
/// <param name="Status">The new status: active or archived.</param>
/// <param name="IsConfidential">The new classification; sending it needs a role that sees confidential documents.</param>
public sealed record UpdateDocumentCommand(Guid Id, Optional<string?> Title, Optional<string?> Status, Optional<bool?> IsConfidential)
    : ICommand<DmsDocumentDto>, ITransactionalRequest;
