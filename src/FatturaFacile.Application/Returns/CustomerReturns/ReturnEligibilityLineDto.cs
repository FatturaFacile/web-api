// <copyright file="ReturnEligibilityLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// A line of a return priced from its source document.
/// </summary>
/// <param name="Index">The position of the line in the request.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price of the sale, after discount.</param>
/// <param name="TaxRate">The VAT rate of the sale.</param>
/// <param name="LineTotal">The value of the line.</param>
public sealed record ReturnEligibilityLineDto(int Index, Guid? ProductId, string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate, decimal LineTotal);
