// <copyright file="ListDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the documents the caller may see.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Q">Text searched in the title, description, type and file name.</param>
/// <param name="FolderId">Only the documents of this folder.</param>
/// <param name="DocumentType">Only this type of document.</param>
/// <param name="Status">Only this status.</param>
/// <param name="MetadataKey">Only documents whose metadata has this key.</param>
/// <param name="MetadataValue">With the key, only documents whose metadata has this text value.</param>
/// <param name="CheckedOut">True for the documents somebody holds, false for the others.</param>
public sealed record ListDocumentsQuery(
    GridRequest Grid,
    string? Q,
    Guid? FolderId,
    string? DocumentType,
    string? Status,
    string? MetadataKey,
    string? MetadataValue,
    string? CheckedOut) : IRequest<GridResult<DmsDocumentDto>>;
