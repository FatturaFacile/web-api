// <copyright file="CreateComparisonOrdersInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The allocations to turn into purchase orders.</summary>
public sealed class CreateComparisonOrdersInput
{
    /// <summary>Gets or sets the allocations.</summary>
    public IReadOnlyList<PurchaseAllocationInput>? Allocations { get; set; }

    /// <summary>Gets or sets the order date.</summary>
    public DateOnly? OrderDate { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }
}
