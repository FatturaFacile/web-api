// <copyright file="EmployeeDocumentListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>The grid columns of the personnel file.</summary>
public static class EmployeeDocumentListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<EmployeeDocument> Columns { get; } = new GridColumnMap<EmployeeDocument>()
        .Add("id", x => x.Id)
        .Add("document_type", x => x.DocumentType)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("issue_date", x => x.IssueDate)
        .Add("expiry_date", x => x.ExpiryDate)
        .Add("retention_until", x => x.RetentionUntil)
        .Add("created_at", x => x.CreatedAt);
}
