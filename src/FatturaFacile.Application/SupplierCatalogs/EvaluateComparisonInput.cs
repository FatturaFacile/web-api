// <copyright file="EvaluateComparisonInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The materials of a price comparison and the chosen suppliers.</summary>
public sealed class EvaluateComparisonInput
{
    /// <summary>Gets or sets the lines.</summary>
    public IReadOnlyList<ComparisonLineInput>? Lines { get; set; }

    /// <summary>Gets or sets the quote id.</summary>
    public Guid? QuoteId { get; set; }

    /// <summary>Gets or sets the bom id.</summary>
    public Guid? BomId { get; set; }

    /// <summary>Gets or sets the purchase request id.</summary>
    public Guid? PurchaseRequestId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal? Quantity { get; set; }

    /// <summary>Gets or sets the overrides.</summary>
    public IReadOnlyDictionary<string, Guid>? Overrides { get; set; }
}
