// <copyright file="UploadDossierDocumentsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Files up to 20 files as new documents linked to a record.</summary>
/// <param name="Type">The type of the record.</param>
/// <param name="Id">The record.</param>
/// <param name="Files">The files.</param>
/// <param name="DocumentType">The type given to every document.</param>
/// <param name="FolderId">The folder of every document.</param>
/// <param name="IsConfidential">The classification of every document; empty keeps the default.</param>
/// <param name="Comment">The comment of the first version of every document.</param>
/// <param name="AllowDuplicate">True to accept files already stored in another document.</param>
/// <param name="TagIds">The tags put on every document; each must exist in the company.</param>
public sealed record UploadDossierDocumentsCommand(
    string Type,
    Guid Id,
    IReadOnlyList<DmsUpload>? Files,
    string? DocumentType,
    Guid? FolderId,
    bool? IsConfidential,
    string? Comment,
    bool? AllowDuplicate,
    IReadOnlyList<Guid?>? TagIds = null) : ICommand<IReadOnlyList<DmsDossierUploadResultDto>>, ITransactionalRequest;
