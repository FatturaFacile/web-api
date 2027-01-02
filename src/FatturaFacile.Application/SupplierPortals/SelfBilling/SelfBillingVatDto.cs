// <copyright file="SelfBillingVatDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The totals of one VAT rate, exact decimals as text.</summary>
/// <param name="Rate">The rate.</param>
/// <param name="Nature">The nature.</param>
/// <param name="LegalReference">The legal reference.</param>
/// <param name="Taxable">The taxable.</param>
/// <param name="Tax">The tax.</param>
public sealed record SelfBillingVatDto(string Rate, string? Nature, string? LegalReference, string Taxable, string Tax);
