// <copyright file="TaxSettlementLipeBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Taxation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Builds the periodic VAT liquidation communication (LIPE) of a settlement (Laravel "TaxSettlementExportService::lipe") with the
/// existing <see cref="LipeXmlBuilder"/>: the identifiers come from the tenant, the declarant from the VAT settings.
/// </summary>
public static class TaxSettlementLipeBuilder
{
    private const string ItalianPrefix = "IT";
    private const string XmlContentType = "application/xml";

    /// <summary>
    /// Builds the LIPE file of a settlement.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="settings">The VAT settings.</param>
    /// <returns>The XML file.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The periodicity is semiannual or the company has no VAT number.</exception>
    public static LedgerExportFile Build(VatSettlement settlement, Tenant tenant, VatTaxSettingValues settings)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(settings);
        if (string.Equals(settlement.PeriodType, VatPeriodicities.Semiannual, StringComparison.Ordinal))
        {
            throw TaxSettlementErrors.Refuse("period_type", "The LIPE communication is made for monthly and quarterly settlements.");
        }

        var vatNumber = Normalize(tenant.VatNumber);
        if (vatNumber.StartsWith(ItalianPrefix, StringComparison.Ordinal))
        {
            vatNumber = vatNumber[ItalianPrefix.Length..];
        }

        if (vatNumber.Length == 0)
        {
            throw TaxSettlementErrors.Refuse("vat_number", "The company has no VAT number.");
        }

        var monthly = string.Equals(settlement.PeriodType, VatPeriodicities.Monthly, StringComparison.Ordinal);
        var taxCode = string.IsNullOrWhiteSpace(tenant.FiscalCode) ? vatNumber : Normalize(tenant.FiscalCode);
        var declarant = string.IsNullOrWhiteSpace(settings.DeclarantTaxCode) ? null : Normalize(settings.DeclarantTaxCode);
        var data = new LipeData
        {
            TaxCode = taxCode,
            VatNumber = vatNumber,
            Year = settlement.Year,
            Month = monthly ? settlement.Period : null,
            Quarter = monthly ? null : settlement.Period,
            DeclarantTaxCode = string.Equals(declarant, taxCode, StringComparison.Ordinal) ? null : declarant,
            DeclarantRoleCode = string.IsNullOrWhiteSpace(settings.DeclarantRoleCode) ? "1" : settings.DeclarantRoleCode,
            ActiveOperations = settlement.TaxableTurnover,
            PassiveOperations = settlement.PassiveOperations,
            OutputVat = settlement.OutputVatAmount,
            InputVat = settlement.InputVatAmount,
            PreviousCredit = settlement.PriorCreditUsed,
            Interest = settlement.InterestAmount,
            Payable = settlement.PayableAmount,
        };
        return new LedgerExportFile(LipeXmlBuilder.Build(data), XmlContentType, LipeXmlBuilder.FileName(data));
    }

    private static string Normalize(string? value) => (value ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
}
