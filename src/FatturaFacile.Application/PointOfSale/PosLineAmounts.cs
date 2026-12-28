// <copyright file="PosLineAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The amounts of one line.</summary>
/// <param name="Net">Without VAT.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="Gross">With VAT.</param>
public sealed record PosLineAmounts(decimal Net, decimal Vat, decimal Gross);
