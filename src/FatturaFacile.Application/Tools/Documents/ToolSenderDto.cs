// <copyright file="ToolSenderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Documents;

/// <summary>The company as the sender of a new document; unknown values are empty.</summary>
/// <param name="Name">The legal name.</param>
/// <param name="Street">The street.</param>
/// <param name="HouseNumber">The building number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Town">The town.</param>
/// <param name="Country">The two-letter country code.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="Iban">The QR-IBAN, or the IBAN.</param>
public sealed record ToolSenderDto(string Name, string Street, string HouseNumber, string PostalCode, string Town, string Country, string VatNumber, string Iban);
