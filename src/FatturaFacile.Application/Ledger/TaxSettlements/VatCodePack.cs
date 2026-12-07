// <copyright file="VatCodePack.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The VAT codes of a country, ready to import into a tenant.
/// </summary>
/// <param name="Country">The ISO country code.</param>
/// <param name="Name">The name of the country.</param>
/// <param name="Codes">The VAT codes.</param>
public sealed record VatCodePack(string Country, string Name, IReadOnlyList<VatCodeDefinition> Codes);
