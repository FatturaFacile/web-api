// <copyright file="RmaSourceLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// A line of an original sale with the quantity that can still be returned (Laravel "ReturnEligibilityService::describe").
/// </summary>
/// <param name="SourceLineId">The line of the invoice or of the sales order.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="QuantitySold">The quantity sold.</param>
/// <param name="QuantityReturned">The quantity other returns already took back.</param>
/// <param name="QuantityAvailable">The quantity that can still be returned.</param>
/// <param name="UnitPrice">The price per unit net of VAT and discount.</param>
/// <param name="TaxRate">The VAT rate.</param>
public sealed record RmaSourceLineDto(
    Guid SourceLineId,
    Guid ProductId,
    string Description,
    decimal QuantitySold,
    decimal QuantityReturned,
    decimal QuantityAvailable,
    decimal UnitPrice,
    decimal TaxRate);
