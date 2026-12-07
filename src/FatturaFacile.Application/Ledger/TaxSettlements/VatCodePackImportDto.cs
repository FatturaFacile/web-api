// <copyright file="VatCodePackImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The result of the import of a VAT code pack.
/// </summary>
/// <param name="Country">The ISO country code.</param>
/// <param name="Created">The number of codes that were created.</param>
/// <param name="Skipped">The number of codes the tenant had already.</param>
/// <param name="Total">The number of codes of the pack.</param>
public sealed record VatCodePackImportDto(string Country, int Created, int Skipped, int Total);
