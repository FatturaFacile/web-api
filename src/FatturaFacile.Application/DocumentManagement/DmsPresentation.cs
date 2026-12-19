// <copyright file="DmsPresentation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>What the presenter loaded around one document.</summary>
/// <param name="FolderNames">The names of the folders of every presented document.</param>
/// <param name="Versions">The versions of the document.</param>
/// <param name="Links">The links of the document.</param>
/// <param name="LinkLabels">The names of the linked records; empty when the list does not show them.</param>
/// <param name="OcrStatuses">The OCR status of every version of every presented document.</param>
/// <param name="Tags">The tags of the document, by name.</param>
internal sealed record DmsPresentation(
    Dictionary<Guid, string> FolderNames,
    List<DmsDocumentVersion> Versions,
    List<DmsDocumentLink> Links,
    IReadOnlyList<string>? LinkLabels,
    Dictionary<Guid, string> OcrStatuses,
    List<DmsTag> Tags);
