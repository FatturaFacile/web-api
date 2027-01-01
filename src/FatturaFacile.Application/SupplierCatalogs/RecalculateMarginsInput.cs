// <copyright file="RecalculateMarginsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Which prices to recalculate and how.</summary>
public sealed class RecalculateMarginsInput
{
    /// <summary>Gets or sets the item ids.</summary>
    public IReadOnlyList<Guid>? ItemIds { get; set; }

    /// <summary>Gets or sets the mode.</summary>
    public string? Mode { get; set; }

    /// <summary>Gets or sets a value indicating whether update draft quotes.</summary>
    public bool? UpdateDraftQuotes { get; set; }
}
