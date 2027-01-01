// <copyright file="CrmCatalogCounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>What the catalog installation created.</summary>
public sealed class CrmCatalogCounts
{
    /// <summary>Gets or sets the pipelines.</summary>
    public int Pipelines { get; set; }

    /// <summary>Gets or sets the stages.</summary>
    public int Stages { get; set; }

    /// <summary>Gets or sets the loss reasons.</summary>
    public int LossReasons { get; set; }
}
