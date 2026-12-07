// <copyright file="VatCodePackDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// A VAT code pack as the API lists it.
/// </summary>
/// <param name="Country">The ISO country code.</param>
/// <param name="Name">The name of the country.</param>
/// <param name="CodeCount">The number of codes of the pack.</param>
/// <param name="ImportedCount">The number of codes the tenant has already.</param>
/// <param name="Imported">Whether the tenant has every code of the pack.</param>
public sealed record VatCodePackDto(string Country, string Name, int CodeCount, int ImportedCount, bool Imported);
