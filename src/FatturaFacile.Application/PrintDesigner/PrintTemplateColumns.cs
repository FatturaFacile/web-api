// <copyright file="PrintTemplateColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The grid columns of the print templates.</summary>
public static class PrintTemplateColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PrintDocumentTemplate> Map { get; } = new GridColumnMap<PrintDocumentTemplate>()
        .Add("id", t => t.Id)
        .Add("name", t => t.Name)
        .Add("document_type", t => t.DocumentType)
        .Add("page_size", t => t.PageSize)
        .Add("orientation", t => t.Orientation)
        .Add("is_default_for_tenant", t => t.IsDefaultForTenant)
        .Add("is_active", t => t.IsActive)
        .Add("version_number", t => t.VersionNumber);
}
