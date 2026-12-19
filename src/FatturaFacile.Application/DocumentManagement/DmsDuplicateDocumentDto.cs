// <copyright file="DmsDuplicateDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>One document of a group of duplicates.</summary>
/// <param name="Id">The document.</param>
/// <param name="Title">The title.</param>
/// <param name="FolderId">The folder.</param>
/// <param name="CreatedAt">When the document was created.</param>
public sealed record DmsDuplicateDocumentDto(Guid Id, string Title, Guid? FolderId, DateTime? CreatedAt);
