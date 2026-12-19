// <copyright file="DmsNewDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Everything needed to create a document with its first file.</summary>
/// <param name="Title">The title.</param>
/// <param name="DocumentType">The type of the document.</param>
/// <param name="FolderId">The folder.</param>
/// <param name="IsConfidential">The classification; empty keeps the default.</param>
/// <param name="AllowDuplicate">True to accept a file already stored in another document.</param>
/// <param name="Upload">The first file.</param>
/// <param name="ContentType">The content type of the file.</param>
/// <param name="Info">The comment and origin of the first version.</param>
/// <param name="Action">The audit action of the creation.</param>
/// <param name="TagIds">The tags to put on the document; each must exist in the company.</param>
public sealed record DmsNewDocument(
    string Title,
    string? DocumentType,
    Guid? FolderId,
    bool? IsConfidential,
    bool AllowDuplicate,
    DmsUpload Upload,
    string ContentType,
    DmsVersionInfo Info,
    string Action,
    IReadOnlyList<Guid>? TagIds = null);
