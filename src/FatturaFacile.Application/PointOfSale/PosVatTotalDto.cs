// <copyright file="PosVatTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The totals of one VAT rate.</summary>
/// <param name="Rate">The rate.</param>
/// <param name="Net">Without VAT.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="Gross">With VAT.</param>
public sealed record PosVatTotalDto(decimal Rate, decimal Net, decimal Vat, decimal Gross);
