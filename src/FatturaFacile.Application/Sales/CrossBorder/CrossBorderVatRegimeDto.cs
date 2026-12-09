// <copyright file="CrossBorderVatRegimeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// The VAT treatment of a cross-border supply of goods.
/// </summary>
/// <param name="Regime">The regime code.</param>
/// <param name="VatExempt">Whether the supply is exempt.</param>
/// <param name="ReverseCharge">Whether the buyer accounts for the tax.</param>
/// <param name="RequiresVies">Whether the VAT number must be checked on VIES.</param>
/// <param name="RequiresIntrastat">Whether Intrastat applies.</param>
/// <param name="RequiresCustomsDeclaration">Whether a customs declaration is needed.</param>
public sealed record CrossBorderVatRegimeDto(
    string Regime,
    bool VatExempt,
    bool ReverseCharge,
    bool RequiresVies,
    bool RequiresIntrastat,
    bool RequiresCustomsDeclaration);
