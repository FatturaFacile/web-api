// <copyright file="ItalianVatLipeDataFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Reads the LIPE module of an Italian VAT settlement of the general ledger.
/// </summary>
public static class ItalianVatLipeDataFactory
{
    private const string ItalianPrefix = "IT";
    private const int VatNumberLength = 11;

    /// <summary>Builds the module of a settlement.</summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="settings">The VAT settings.</param>
    /// <returns>The module.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The company has no Italian VAT number.</exception>
    public static ItalianVatLipeModuleData Create(VatSettlement settlement, Tenant tenant, VatTaxSetting settings)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(settings);

        var vatNumber = Alphanumeric(tenant.VatNumber);
        if (vatNumber.StartsWith(ItalianPrefix, StringComparison.Ordinal))
        {
            vatNumber = vatNumber[ItalianPrefix.Length..];
        }

        if (vatNumber.Length != VatNumberLength)
        {
            throw ItalianVatRefusals.LipeVatNumber();
        }

        var taxCode = string.IsNullOrWhiteSpace(tenant.FiscalCode) ? vatNumber : Alphanumeric(tenant.FiscalCode);
        var declarant = Alphanumeric(settings.DeclarantTaxCode);
        var from = settlement.PeriodFrom;
        var monthly = IsMonthly(settlement);

        return new ItalianVatLipeModuleData
        {
            TaxCode = taxCode,
            VatNumber = vatNumber,
            Year = from.Year,
            Month = monthly ? from.Month : null,
            Quarter = monthly ? null : ((from.Month - 1) / 3) + 1,
            DeclarantTaxCode = declarant.Length == 0 || string.Equals(declarant, taxCode, StringComparison.Ordinal) ? null : declarant,
            DeclarantRoleCode = string.IsNullOrWhiteSpace(settings.DeclarantRoleCode) ? "1" : settings.DeclarantRoleCode,
            ActiveOperations = settlement.TaxableTurnover,
            PassiveOperations = settlement.PassiveOperations,
            OutputVat = settlement.OutputVatAmount,
            InputVat = settlement.InputVatAmount,
            PreviousDebit = settlement.PreviousDebit,
            PreviousCredit = settlement.PriorCreditUsed,
            Interest = settlement.InterestAmount,
            Payable = settlement.PayableAmount,
        };
    }

    /// <summary>Determines whether a settlement covers a single month.</summary>
    /// <param name="settlement">The settlement.</param>
    /// <returns><see langword="true"/> for a monthly settlement.</returns>
    public static bool IsMonthly(VatSettlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return settlement.PeriodFrom.Year == settlement.PeriodTo.Year && settlement.PeriodFrom.Month == settlement.PeriodTo.Month;
    }

    private static string Alphanumeric(string? value) =>
        string.Concat((value ?? string.Empty).Where(char.IsAsciiLetterOrDigit)).ToUpperInvariant();
}
