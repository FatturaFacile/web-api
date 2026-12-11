// <copyright file="RmaSourceLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// A line of a document a customer can return goods against, with what can still be returned.
/// </summary>
/// <param name="SourceItemId">The line of the document.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="QuantitySold">The quantity sold.</param>
/// <param name="QuantityReturned">The quantity other returns already took back.</param>
/// <param name="QuantityAvailable">The quantity that can still be returned.</param>
/// <param name="UnitPrice">The unit price after the discount of the line.</param>
public sealed record RmaSourceLineDto(
    Guid SourceItemId,
    Guid ProductId,
    string Description,
    decimal QuantitySold,
    decimal QuantityReturned,
    decimal QuantityAvailable,
    decimal UnitPrice);
