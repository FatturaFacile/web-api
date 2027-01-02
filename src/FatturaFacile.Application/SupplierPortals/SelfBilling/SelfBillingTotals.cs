// <copyright file="SelfBillingTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The totals of a document.</summary>
/// <param name="Net">The net.</param>
/// <param name="Tax">The tax.</param>
/// <param name="Gross">The gross.</param>
/// <param name="Breakdown">The breakdown.</param>
public sealed record SelfBillingTotals(decimal Net, decimal Tax, decimal Gross, IReadOnlyList<SelfBillingVatDto> Breakdown);
