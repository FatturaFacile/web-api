// <copyright file="MemberBalanceBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The first step of the consolidation: translates the balances of every member into the group currency (balance sheet accounts at the
/// closing rate, income statement accounts at the average rate, equity at the historical rate when the group fixed one) and puts them in the group chart through the group account mappings. A
/// member that is fully consolidated counts for 100 percent, a proportional one for its ownership, one carried at equity for nothing: its
/// share of the result is booked as an equity method adjustment instead. The difference that the translation leaves in the balances of a
/// member is booked as a translation difference adjustment on the translation reserve account.
/// </summary>
public static class MemberBalanceBuilder
{
    private const decimal Full = 100m;

    /// <summary>
    /// Builds the balances and the adjustments of the members.
    /// </summary>
    /// <param name="workspace">The workspace of the run.</param>
    /// <exception cref="Exceptions.RequestValidationException">The group needs a mapping for every account and an account has none.</exception>
    public static void Build(ConsolidationWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        var inputs = workspace.Inputs;
        var mappings = inputs.Mappings.GroupBy(m => (m.MemberTenantId, m.AccountId)).ToDictionary(g => g.Key, g => g.First());
        var unmapped = false;
        foreach (var input in inputs.Members)
        {
            var share = ShareOf(input.Member);
            foreach (var account in input.Ledger.Accounts)
            {
                _ = mappings.TryGetValue((input.Member.MemberTenantId, account.AccountId), out var mapping);
                unmapped |= mapping is null;
                workspace.AddBalance(BalanceOf(workspace, input, account, mapping, share));
            }

            PostTranslationDifference(workspace, input, share);
            PostEquityMethod(workspace, input);
        }

        if (unmapped && inputs.Group.RequireAccountMapping)
        {
            throw ConsolidationErrors.Invalid("group_id", ConsolidationErrors.MappingRequiredMessage);
        }
    }

    private static decimal ShareOf(ConsolidationMember member) => member.ConsolidationMethod switch
    {
        ConsolidationVocabulary.MethodFull => Full,
        ConsolidationVocabulary.MethodProportional => member.OwnershipPercentage,
        _ => 0m,
    };

    private static (string Basis, decimal Rate) RateOf(ConsolidationMemberInput input, bool sameCurrency, string accountType)
    {
        if (sameCurrency)
        {
            return (ConsolidationVocabulary.RateNone, 1m);
        }

        if (LedgerBalanceReader.IncomeTypes.Contains(accountType, StringComparer.Ordinal))
        {
            return (ConsolidationVocabulary.RateAverage, input.AverageRate);
        }

        return input.HistoricalRate is { } historical && string.Equals(accountType, LedgerAccountTypes.Equity, StringComparison.Ordinal)
            ? (ConsolidationVocabulary.RateHistorical, historical)
            : (ConsolidationVocabulary.RateClosing, input.ClosingRate);
    }

    private static ConsolidationRunBalance BalanceOf(ConsolidationWorkspace workspace, ConsolidationMemberInput input, MemberAccountBalance account, ConsolidationAccountMapping? mapping, decimal share)
    {
        var groupCurrency = workspace.Inputs.Group.GroupCurrency;
        var sameCurrency = string.Equals(input.Ledger.Currency, groupCurrency, StringComparison.OrdinalIgnoreCase);
        var (basis, rate) = RateOf(input, sameCurrency, account.AccountType);
        return new ConsolidationRunBalance(
            workspace.RunId,
            input.Member.MemberTenantId,
            account.AccountId,
            mapping?.GroupAccountCode ?? account.AccountCode,
            mapping?.GroupAccountName ?? account.AccountName,
            account.AccountType,
            input.Member.ConsolidationMethod,
            input.Member.OwnershipPercentage,
            input.Ledger.Currency,
            account.Net,
            basis,
            ConsolidationNumbers.Rate(rate),
            ConsolidationNumbers.Amount(account.Net * rate),
            share);
    }

    private static void PostTranslationDifference(ConsolidationWorkspace workspace, ConsolidationMemberInput input, decimal share)
    {
        var tenantId = input.Member.MemberTenantId;
        if (share == 0m || string.Equals(input.Ledger.Currency, workspace.Inputs.Group.GroupCurrency, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var residual = -workspace.Balances.Where(b => b.MemberTenantId == tenantId).Sum(b => b.Contribution);
        _ = workspace.Post(
            ConsolidationVocabulary.AdjustmentTranslationDifference,
            relationId: null,
            tenantId,
            "Translation difference of " + input.Name,
            [new AdjustmentLineSpec(tenantId, workspace.Inputs.Group.TranslationReserveCode, "Translation reserve", LedgerAccountTypes.Equity, residual)]);
    }

    private static void PostEquityMethod(ConsolidationWorkspace workspace, ConsolidationMemberInput input)
    {
        if (!string.Equals(input.Member.ConsolidationMethod, ConsolidationVocabulary.MethodEquity, StringComparison.Ordinal))
        {
            return;
        }

        var tenantId = input.Member.MemberTenantId;
        var profit = -workspace.Balances
            .Where(b => b.MemberTenantId == tenantId && LedgerBalanceReader.IncomeTypes.Contains(b.AccountType, StringComparer.Ordinal))
            .Sum(b => b.GroupNet);
        var share = ConsolidationNumbers.Amount(profit * input.Member.OwnershipPercentage / Full);
        var group = workspace.Inputs.Group;
        _ = workspace.Post(
            ConsolidationVocabulary.AdjustmentEquityMethod,
            relationId: null,
            tenantId,
            "Share of the result of " + input.Name + " carried at equity",
            [
                new AdjustmentLineSpec(tenantId, group.EquityMethodReserveCode, "Equity method investment", LedgerAccountTypes.Asset, share),
                new AdjustmentLineSpec(tenantId, group.EquityMethodResultCode, "Result of entities carried at equity", LedgerAccountTypes.Revenue, -share),
            ]);
    }
}
