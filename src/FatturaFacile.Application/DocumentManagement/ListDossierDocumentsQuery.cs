// <copyright file="ListDossierDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the documents of the dossier of a record that the caller may see.</summary>
/// <param name="Type">The type of the record.</param>
/// <param name="Id">The record.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Q">Text searched in the title, description, type and file name.</param>
/// <param name="FolderId">Only the documents of this folder.</param>
/// <param name="DocumentType">Only this type of document.</param>
/// <param name="Source">Only documents that came from this source.</param>
/// <param name="Confidential">True for the confidential documents, false for the others.</param>
/// <param name="DateFrom">Only documents filed on or after this day.</param>
/// <param name="DateTo">Only documents filed on or before this day.</param>
public sealed record ListDossierDocumentsQuery(
    string Type,
    Guid Id,
    GridRequest Grid,
    string? Q,
    Guid? FolderId,
    string? DocumentType,
    string? Source,
    string? Confidential,
    DateOnly? DateFrom,
    DateOnly? DateTo) : IRequest<GridResult<DmsDocumentDto>>;
