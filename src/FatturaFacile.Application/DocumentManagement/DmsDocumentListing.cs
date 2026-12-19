// <copyright file="DmsDocumentListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The grid columns of the document list.</summary>
public static class DmsDocumentListing
{
    /// <summary>Gets the columns of the documents.</summary>
    public static GridColumnMap<DmsDocument> Documents { get; } = new GridColumnMap<DmsDocument>()
        .Add("id", x => x.Id)
        .Add("title", x => x.Title)
        .Add("folder_id", x => x.FolderId)
        .Add("document_type", x => x.DocumentType)
        .Add("status", x => x.Status)
        .Add("current_version", x => x.CurrentVersion)
        .Add("is_confidential", x => x.IsConfidential)
        .Add("source", x => x.Source)
        .Add("legal_hold", x => x.LegalHold)
        .Add("created_at", x => x.CreatedAt)
        .Add("updated_at", x => x.UpdatedAt);
}
