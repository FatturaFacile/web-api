// <copyright file="ConsignmentReplenishmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A Min-Max restock suggestion.
/// </summary>
public sealed record ConsignmentReplenishmentDto
{
    /// <summary>Gets the agreement.</summary>
    public required Guid AgreementId { get; init; }

    /// <summary>Gets the partner name.</summary>
    public string? PartnerName { get; init; }

    /// <summary>Gets the direction.</summary>
    public required string Direction { get; init; }

    /// <summary>Gets the product.</summary>
    public required Guid ProductId { get; init; }

    /// <summary>Gets the product name.</summary>
    public required string ProductName { get; init; }

    /// <summary>Gets the open quantity.</summary>
    public required decimal RemainingQty { get; init; }

    /// <summary>Gets the threshold.</summary>
    public required decimal MinStockThreshold { get; init; }

    /// <summary>Gets the target.</summary>
    public decimal? MaxStockThreshold { get; init; }

    /// <summary>Gets the suggested quantity.</summary>
    public required decimal SuggestedQty { get; init; }
}
