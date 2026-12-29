// <copyright file="BillingTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The amounts of an invoice or quote.</summary>
/// <param name="Amounts">The net amount of each line in the order entered; none for a line without price or quantity.</param>
/// <param name="VatRows">The VAT per rate, highest first; empty without VAT.</param>
/// <param name="Net">The total without VAT.</param>
/// <param name="Tax">The total VAT.</param>
/// <param name="Total">The total to pay.</param>
public sealed record BillingTotals(IReadOnlyList<decimal?> Amounts, IReadOnlyList<BillingVatDto> VatRows, decimal Net, decimal Tax, decimal Total);
