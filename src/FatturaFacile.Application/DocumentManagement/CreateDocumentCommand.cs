// <copyright file="CreateDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Uploads a file as a new document.</summary>
/// <param name="Title">The title.</param>
/// <param name="File">The file.</param>
/// <param name="Comment">The comment of the upload.</param>
/// <param name="AllowDuplicate">True to accept a file already stored in another document.</param>
/// <param name="IsConfidential">The classification; sending it needs a role that sees confidential documents.</param>
public sealed record CreateDocumentCommand(string? Title, DmsUpload? File, string? Comment, bool? AllowDuplicate, bool? IsConfidential)
    : ICommand<DmsDocumentDto>, ITransactionalRequest;
