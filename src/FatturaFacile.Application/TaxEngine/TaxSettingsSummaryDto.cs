// <copyright file="TaxSettingsSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The cross-border settings shown with the summary.</summary>
/// <param name="FiscalCountry">The fiscal country.</param>
/// <param name="ViesActive">VIES registration.</param>
/// <param name="VatIdentificationNumber">VAT number.</param>
/// <param name="OssVoluntaryOptIn">OSS option.</param>
/// <param name="IossRegistered">IOSS registration.</param>
/// <param name="IossNumber">IOSS number.</param>
/// <param name="ChMailOrderOptIn">Mail-order option.</param>
/// <param name="ChMailOrderRegisteredAt">Mail-order registration.</param>
public sealed record TaxSettingsSummaryDto(
    string FiscalCountry,
    bool ViesActive,
    string? VatIdentificationNumber,
    bool OssVoluntaryOptIn,
    bool IossRegistered,
    string? IossNumber,
    bool ChMailOrderOptIn,
    DateOnly? ChMailOrderRegisteredAt);
