// <copyright file="ConsolidationGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A consolidation group as the API returns it (Laravel "ConsolidationGroupResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="GroupCurrency">The group currency.</param>
/// <param name="TranslationReserveCode">The code of the translation reserve account.</param>
/// <param name="ConsolidationDifferenceCode">The code of the consolidation difference account.</param>
/// <param name="EquityMethodResultCode">The code of the equity method result account.</param>
/// <param name="EquityMethodReserveCode">The code of the equity method reserve account.</param>
/// <param name="EliminationDifferencePolicy">The policy of the elimination differences.</param>
/// <param name="GoodwillMethod">The goodwill method.</param>
/// <param name="GoodwillAmortisationYears">The years of the goodwill amortisation.</param>
/// <param name="RequireAccountMapping">Whether every account of a member needs a group account mapping.</param>
/// <param name="DeferredTaxOnUnrealisedProfit">Whether deferred taxes are recognised on the unrealised profit.</param>
/// <param name="UnrealisedProfitTaxRate">The tax rate of the unrealised profit with four decimals, if any.</param>
/// <param name="FairValueFirstYearRule">The rule of the fair value adjustments of the first year.</param>
/// <param name="GoodwillTranslation">The translation of the goodwill.</param>
/// <param name="NegativeGoodwillTreatment">The treatment of a negative goodwill.</param>
/// <param name="SyntheticAccounts">The account code of every synthetic account role.</param>
/// <param name="IsActive">Whether the group is active.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Members">The members, when they are loaded.</param>
/// <param name="Relations">The intercompany relations, when they are loaded.</param>
public sealed record ConsolidationGroupDto(
    Guid Id,
    string Name,
    string GroupCurrency,
    string TranslationReserveCode,
    string ConsolidationDifferenceCode,
    string EquityMethodResultCode,
    string EquityMethodReserveCode,
    string EliminationDifferencePolicy,
    string GoodwillMethod,
    int? GoodwillAmortisationYears,
    bool RequireAccountMapping,
    bool DeferredTaxOnUnrealisedProfit,
    string? UnrealisedProfitTaxRate,
    string FairValueFirstYearRule,
    string GoodwillTranslation,
    string NegativeGoodwillTreatment,
    IReadOnlyDictionary<string, string> SyntheticAccounts,
    bool IsActive,
    string? Notes,
    IReadOnlyList<ConsolidationMemberDto>? Members,
    IReadOnlyList<IntercompanyRelationDto>? Relations)
{
    /// <summary>
    /// Builds the DTO of a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="members">The members, or <see langword="null"/> when they are not loaded.</param>
    /// <param name="relations">The relations, or <see langword="null"/> when they are not loaded.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationGroupDto From(ConsolidationGroup group, IReadOnlyList<ConsolidationMemberDto>? members, IReadOnlyList<IntercompanyRelationDto>? relations)
    {
        ArgumentNullException.ThrowIfNull(group);
        return new ConsolidationGroupDto(
            group.Id,
            group.Name,
            group.GroupCurrency,
            group.TranslationReserveCode,
            group.ConsolidationDifferenceCode,
            group.EquityMethodResultCode,
            group.EquityMethodReserveCode,
            group.EliminationDifferencePolicy,
            group.GoodwillMethod,
            group.GoodwillAmortisationYears,
            group.RequireAccountMapping,
            group.DeferredTaxOnUnrealisedProfit,
            group.UnrealisedProfitTaxRate is { } rate ? AccrualAmounts.Text4(rate) : null,
            group.FairValueFirstYearRule,
            group.GoodwillTranslation,
            group.NegativeGoodwillTreatment,
            ConsolidationVocabulary.SyntheticDefaults.Keys.ToDictionary(role => role, group.SyntheticCode, StringComparer.Ordinal),
            group.IsActive,
            group.Notes,
            members,
            relations);
    }
}
