// <copyright file="DocumentListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>The sortable and filterable columns of documents.</summary>
public static class DocumentListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<TechnicalDocument> Columns { get; } = new GridColumnMap<TechnicalDocument>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("title", x => x.Title)
        .Add("category", x => x.Category)
        .Add("status", x => x.Status)
        .Add("current_version", x => x.CurrentVersion)
        .Add("created_at", x => x.CreatedAt);
}
