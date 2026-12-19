// <copyright file="SearchDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Searches the documents the caller may see, newest first, with a snippet around the searched text.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Q">Text searched in the title, description, file names and the text read from the files.</param>
/// <param name="LinkableType">Only documents linked to a record of this type.</param>
/// <param name="LinkableId">Only documents linked to this record.</param>
/// <param name="DocumentType">Only this type of document.</param>
/// <param name="FolderId">Only the documents of this folder.</param>
/// <param name="Tags">Only documents that carry every one of these tag names.</param>
/// <param name="DateFrom">Only documents created on or after this day.</param>
/// <param name="DateTo">Only documents created on or before this day.</param>
/// <param name="SignatureStatus">Only documents in this signature state.</param>
/// <param name="Source">Only documents that came from this source.</param>
/// <param name="Confidential">True for the confidential documents, false for the others.</param>
public sealed record SearchDocumentsQuery(
    GridRequest Grid,
    string? Q,
    string? LinkableType,
    Guid? LinkableId,
    string? DocumentType,
    Guid? FolderId,
    IReadOnlyList<string>? Tags,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    string? SignatureStatus,
    string? Source,
    string? Confidential) : IRequest<GridResult<DmsDocumentDto>>;
