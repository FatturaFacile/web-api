// <copyright file="CaptureDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Files the picture of a page taken by the camera of a device as a new document.</summary>
/// <param name="File">The picture.</param>
/// <param name="Title">The title; empty names the document after the time of the scan.</param>
/// <param name="DocumentType">The type of the document.</param>
/// <param name="FolderId">The folder.</param>
/// <param name="IsConfidential">The classification; sending it needs a role that sees confidential documents.</param>
/// <param name="AllowDuplicate">True to accept a picture already stored in another document.</param>
/// <param name="TagIds">The tags to apply; checked but not stored until the tags arrive.</param>
/// <param name="LinkableType">The type of the record to link; checked but not stored until the links arrive.</param>
/// <param name="LinkableId">The record to link; checked but not stored until the links arrive.</param>
/// <param name="Capture">The corrections the device applied.</param>
public sealed record CaptureDocumentCommand(
    DmsUpload? File,
    string? Title,
    string? DocumentType,
    Guid? FolderId,
    bool? IsConfidential,
    bool? AllowDuplicate,
    IReadOnlyList<Guid?>? TagIds,
    string? LinkableType,
    Guid? LinkableId,
    DmsCaptureInput? Capture)
    : ICommand<DmsDocumentDto>, ITransactionalRequest;
