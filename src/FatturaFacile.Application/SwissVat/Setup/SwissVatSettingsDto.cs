// <copyright file="SwissVatSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// The Swiss VAT configuration of the tenant ("GET|PUT /api/v1/swiss-vat/config", Laravel "SwissVatConfigResource"). A tenant that
/// never saved its configuration sees the defaults, without an id.
/// </summary>
/// <param name="Id">The stored row, or <see langword="null"/> for the defaults.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="UidMwst">The VAT number (UID MWST).</param>
/// <param name="AccountingMethod">The accounting method.</param>
/// <param name="ConsiderationBasis">The consideration basis.</param>
/// <param name="ReportingFrequency">The reporting frequency.</param>
/// <param name="SssRatePrimary">The primary flat rate, with two decimals.</param>
/// <param name="SssRateSecondary">The secondary flat rate, with two decimals.</param>
/// <param name="SssSectorPrimary">The primary flat rate sector.</param>
/// <param name="SssSectorSecondary">The secondary flat rate sector.</param>
/// <param name="RoundingMode">The rounding mode.</param>
/// <param name="AutoDetectBezugsteuer">Whether purchases abroad are checked for the acquisition tax.</param>
/// <param name="BezugsteuerThresholdChf">The threshold of that check, with two decimals.</param>
/// <param name="DefaultCurrency">The default currency.</param>
/// <param name="Canton">The canton.</param>
/// <param name="GlAccounts">The general ledger account mapping (an empty array when none).</param>
/// <param name="UpdatedAt">The last change.</param>
public sealed record SwissVatSettingsDto(
    Guid? Id,
    Guid? TenantId,
    string? UidMwst,
    string AccountingMethod,
    string ConsiderationBasis,
    string ReportingFrequency,
    string? SssRatePrimary,
    string? SssRateSecondary,
    string? SssSectorPrimary,
    string? SssSectorSecondary,
    string RoundingMode,
    bool AutoDetectBezugsteuer,
    string BezugsteuerThresholdChf,
    string DefaultCurrency,
    string? Canton,
    JsonElement GlAccounts,
    string? UpdatedAt)
{
    /// <summary>
    /// Builds the response of a stored configuration.
    /// </summary>
    /// <param name="config">The stored row.</param>
    /// <returns>The response.</returns>
    public static SwissVatSettingsDto From(SwissVatConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        return Build(config.Id, config.TenantId, config.ToValues(), LedgerDateFormat.Instant(config.UpdatedAt));
    }

    /// <summary>
    /// Builds the response of a tenant without a stored configuration.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The defaults.</returns>
    public static SwissVatSettingsDto Default(Guid? tenantId) => Build(id: null, tenantId, SwissVatConfigValues.Defaults, updatedAt: null);

    private static SwissVatSettingsDto Build(Guid? id, Guid? tenantId, SwissVatConfigValues values, string? updatedAt)
    {
        using var accounts = JsonDocument.Parse(string.IsNullOrWhiteSpace(values.GlAccountsJson) ? "[]" : values.GlAccountsJson);
        return new SwissVatSettingsDto(
            id,
            tenantId,
            values.UidMwst,
            values.AccountingMethod,
            values.ConsiderationBasis,
            values.ReportingFrequency,
            values.SssRatePrimary is { } primary ? VatSettlementDto.Two(primary) : null,
            values.SssRateSecondary is { } secondary ? VatSettlementDto.Two(secondary) : null,
            values.SssSectorPrimary,
            values.SssSectorSecondary,
            values.RoundingMode,
            values.AutoDetectBezugsteuer,
            VatSettlementDto.Two(values.BezugsteuerThresholdChf),
            values.DefaultCurrency,
            values.Canton,
            accounts.RootElement.Clone(),
            updatedAt);
    }
}
