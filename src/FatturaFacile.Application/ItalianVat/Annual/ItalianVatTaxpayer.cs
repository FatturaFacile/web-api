// <copyright file="ItalianVatTaxpayer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The taxpayer of the annual summary.
/// </summary>
/// <param name="Name">The legal name.</param>
/// <param name="VatNumber">The Partita IVA.</param>
/// <param name="FiscalCode">The codice fiscale.</param>
public sealed record ItalianVatTaxpayer(string Name, string VatNumber, string FiscalCode);
