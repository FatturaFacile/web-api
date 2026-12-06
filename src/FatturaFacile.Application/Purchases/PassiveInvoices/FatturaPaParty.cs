// <copyright file="FatturaPaParty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// The seller of a received FatturaPA file (the "CedentePrestatore").
/// </summary>
/// <param name="Country">The ISO 3166-1 alpha-2 country of the VAT number.</param>
/// <param name="Vat">The VAT number without the country, or <see langword="null"/>.</param>
/// <param name="FiscalCode">The fiscal code, or <see langword="null"/>.</param>
/// <param name="Name">The company name, or the first and last name.</param>
public sealed record FatturaPaParty(string Country, string? Vat, string? FiscalCode, string Name);
