// <copyright file="InspectionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The body of the quality inspection of a goods receipt (Laravel "InspectGoodsReceiptRequest").
/// </summary>
public sealed record InspectionInput
{
    /// <summary>
    /// Gets the outcome of each inspected line.
    /// </summary>
    public IReadOnlyList<InspectionResultInput>? Results { get; init; }
}
