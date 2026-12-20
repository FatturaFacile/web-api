// <copyright file="ArubaPartyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The sender or the receiver of an invoice.</summary>
/// <param name="Description">The name.</param>
/// <param name="VatCode">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
public sealed record ArubaPartyDto(string? Description, string? VatCode, string? FiscalCode);
