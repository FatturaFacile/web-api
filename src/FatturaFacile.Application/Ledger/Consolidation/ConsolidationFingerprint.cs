// <copyright file="ConsolidationFingerprint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Computes the fingerprint of the inputs of a run: a SHA-256 of the policies of the group, the members with their balances and rates,
/// the mappings, relations, acquisitions, dividends and transactions. A run keeps the fingerprint it was made from; when the inputs change
/// later, the fingerprint of the current inputs is another one and the verification of the run reports it.
/// </summary>
public static class ConsolidationFingerprint
{
    /// <summary>
    /// Computes the fingerprint.
    /// </summary>
    /// <param name="inputs">The inputs of the run.</param>
    /// <returns>The fingerprint: 64 lowercase hexadecimal characters.</returns>
    public static string Compute(ConsolidationInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var text = new StringBuilder();
        var group = inputs.Group;
        Add(text, "group", group.Id, group.GroupCurrency, group.TranslationReserveCode, group.ConsolidationDifferenceCode, group.EquityMethodResultCode, group.EquityMethodReserveCode, group.EliminationDifferencePolicy, group.GoodwillMethod, group.GoodwillAmortisationYears, group.RequireAccountMapping, group.DeferredTaxOnUnrealisedProfit, group.UnrealisedProfitTaxRate, group.FairValueFirstYearRule, group.GoodwillTranslation, group.NegativeGoodwillTreatment);
        foreach (var (role, code) in group.SyntheticAccounts.OrderBy(p => p.Key, StringComparer.Ordinal))
        {
            Add(text, "role", role, code);
        }

        Add(text, "period", inputs.FiscalPeriodId, inputs.YearStart, inputs.PeriodStart, inputs.PeriodEnd);
        foreach (var input in inputs.Members)
        {
            var member = input.Member;
            Add(text, "member", member.MemberTenantId, member.OwnershipPercentage, member.ConsolidationMethod, member.IsParent, member.HolderTenantId, member.FiscalYearOffsetMonths, member.TaxRate, member.ConsolidationBasis, input.Ledger.Currency, input.ClosingRate, input.AverageRate);
            if (input.HistoricalRate is { } historical)
            {
                Add(text, "historical-rate", member.MemberTenantId, historical);
            }

            foreach (var account in input.Ledger.Accounts)
            {
                Add(text, "account", account.AccountId, account.AccountType, account.Net);
            }
        }

        foreach (var mapping in inputs.Mappings)
        {
            Add(text, "mapping", mapping.MemberTenantId, mapping.AccountId, mapping.GroupAccountCode, mapping.GroupAccountName);
        }

        foreach (var input in inputs.Relations)
        {
            Add(text, "relation", input.Relation.Id, input.Relation.EntityATenantId, input.Relation.EntityBTenantId, input.Relation.ToleranceAmount);
            foreach (var mapping in input.Mappings)
            {
                Add(text, "relation-mapping", mapping.MappingType, mapping.AccountAId, mapping.AccountBId);
            }
        }

        foreach (var input in inputs.Acquisitions)
        {
            var acquisition = input.Acquisition;
            Add(text, "acquisition", acquisition.Id, acquisition.MemberTenantId, acquisition.AcquisitionDate, acquisition.Cost, acquisition.NetAssetsAtAcquisition, acquisition.AcquiredPercentage, acquisition.RecogniseDeferredTax, acquisition.DeferredTaxRate, acquisition.InputCurrency, acquisition.ExpectedFutureCharges, acquisition.ProvisionReleaseYears, input.Rate);
            foreach (var adjustment in input.Adjustments)
            {
                Add(text, "fair-value", adjustment.AccountCode, adjustment.AccountType, adjustment.Amount, adjustment.UsefulLifeYears);
            }

            foreach (var impairment in input.Impairments)
            {
                Add(text, "impairment", impairment.FiscalYear, impairment.Amount);
            }
        }

        foreach (var dividend in inputs.Dividends)
        {
            Add(text, "dividend", dividend.Id, dividend.PayerTenantId, dividend.ReceiverTenantId, dividend.DividendDate, dividend.Amount, dividend.IncomeAccountId, dividend.EquityAccountId);
        }

        foreach (var input in inputs.Transactions)
        {
            var transaction = input.Transaction;
            Add(text, "transaction", transaction.Id, transaction.SellerTenantId, transaction.BuyerTenantId, transaction.AssetType, transaction.TransactionDate, transaction.MarginAmount, transaction.RemainingPercentage, transaction.OpeningRemainingPercentage, transaction.UsefulLifeYears, transaction.AssetAccountId, transaction.ProfitAccountId, transaction.DepreciationAccountId, transaction.Currency, input.Rate);
        }

        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
    }

    private static void Add(StringBuilder text, string kind, params object?[] values)
    {
        _ = text.Append(kind);
        foreach (var value in values)
        {
            _ = text.Append('|').Append(value switch
            {
                null => string.Empty,
                IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture),
                _ => value.ToString(),
            });
        }

        _ = text.Append('\n');
    }
}
