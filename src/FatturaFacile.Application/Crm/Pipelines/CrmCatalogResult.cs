// <copyright file="CrmCatalogResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>The answer of the catalog installation.</summary>
public sealed class CrmCatalogResult
{
    /// <summary>Gets or sets the created.</summary>
    public CrmCatalogCounts Created { get; set; } = new();
}
