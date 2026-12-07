// <copyright file="ConsolidationGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A consolidation group (Laravel "ConsolidationGroup", table "gl_consolidation_groups"): the set of companies (the members) that are
/// consolidated into one set of statements in the group currency, with the accounting policies of the consolidation.
/// </summary>
/// <param name="name">The name, unique among the live groups of the tenant.</param>
/// <param name="groupCurrency">The ISO 4217 code of the group currency.</param>
public sealed class ConsolidationGroup(string name, string groupCurrency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 190;

    /// <summary>
    /// The maximum length of an account code.
    /// </summary>
    public const int CodeMaxLength = 40;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The longest amortisation of the goodwill, in years.
    /// </summary>
    public const int MaxAmortisationYears = 100;

    /// <summary>
    /// The number of decimals of the rates.
    /// </summary>
    public const int RateDecimals = 4;

    private readonly Dictionary<string, string> _syntheticAccounts = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the group currency, in capitals.
    /// </summary>
    public string GroupCurrency { get; private set; } = Currency(groupCurrency, nameof(groupCurrency));

    /// <summary>
    /// Gets the code of the translation reserve account.
    /// </summary>
    public string TranslationReserveCode { get; private set; } = "CONS-CTA";

    /// <summary>
    /// Gets the code of the consolidation difference account.
    /// </summary>
    public string ConsolidationDifferenceCode { get; private set; } = "CONS-DIFF";

    /// <summary>
    /// Gets the code of the account of the result of the entities carried at equity.
    /// </summary>
    public string EquityMethodResultCode { get; private set; } = "CONS-EQM-PL";

    /// <summary>
    /// Gets the code of the reserve account of the entities carried at equity.
    /// </summary>
    public string EquityMethodReserveCode { get; private set; } = "CONS-EQM-RES";

    /// <summary>
    /// Gets a value indicating whether the group can be used for new consolidation runs.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the policy of the differences of the eliminations, see <see cref="ConsolidationVocabulary.EliminationDifferencePolicies"/>.
    /// </summary>
    public string EliminationDifferencePolicy { get; private set; } = ConsolidationVocabulary.KeepDifference;

    /// <summary>
    /// Gets the goodwill method, see <see cref="ConsolidationVocabulary.GoodwillMethods"/>.
    /// </summary>
    public string GoodwillMethod { get; private set; } = ConsolidationVocabulary.GoodwillNone;

    /// <summary>
    /// Gets the years over which the goodwill is amortised, if any.
    /// </summary>
    public int? GoodwillAmortisationYears { get; private set; }

    /// <summary>
    /// Gets a value indicating whether every account of a member needs a group account mapping.
    /// </summary>
    public bool RequireAccountMapping { get; private set; }

    /// <summary>
    /// Gets a value indicating whether deferred taxes are recognised on the eliminated unrealised profit.
    /// </summary>
    public bool DeferredTaxOnUnrealisedProfit { get; private set; }

    /// <summary>
    /// Gets the tax rate of the unrealised profit, in percent.
    /// </summary>
    public decimal? UnrealisedProfitTaxRate { get; private set; }

    /// <summary>
    /// Gets the rule of the fair value adjustments of the first year, see <see cref="ConsolidationVocabulary.FairValueFirstYearRules"/>.
    /// </summary>
    public string FairValueFirstYearRule { get; private set; } = ConsolidationVocabulary.ProRata;

    /// <summary>
    /// Gets the translation of the goodwill, see <see cref="ConsolidationVocabulary.GoodwillTranslations"/>.
    /// </summary>
    public string GoodwillTranslation { get; private set; } = ConsolidationVocabulary.Historical;

    /// <summary>
    /// Gets the treatment of a negative goodwill, see <see cref="ConsolidationVocabulary.NegativeGoodwillTreatments"/>.
    /// </summary>
    public string NegativeGoodwillTreatment { get; private set; } = ConsolidationVocabulary.ConsolidationReserve;

    /// <summary>
    /// Gets the account codes the group overrides, by synthetic account role; the other roles use their default code.
    /// </summary>
    public IReadOnlyDictionary<string, string> SyntheticAccounts => _syntheticAccounts;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Finds the account code of a synthetic account role: the code of the group, or the default one.
    /// </summary>
    /// <param name="role">The role, see <see cref="ConsolidationVocabulary.SyntheticDefaults"/>.</param>
    /// <returns>The account code.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The role does not exist.</exception>
    public string SyntheticCode(string role)
    {
        ArgumentNullException.ThrowIfNull(role);
        return _syntheticAccounts.TryGetValue(role, out var code) ? code : DefaultCode(role);
    }

    /// <summary>
    /// Renames the group.
    /// </summary>
    /// <param name="newName">The name.</param>
    public void Rename(string newName) => Name = CatalogText.Required(newName, NameMaxLength, nameof(newName));

    /// <summary>
    /// Changes the group currency.
    /// </summary>
    /// <param name="currency">The ISO 4217 code.</param>
    public void ChangeCurrency(string currency) => GroupCurrency = Currency(currency, nameof(currency));

    /// <summary>
    /// Sets the codes of the system accounts of the consolidation.
    /// </summary>
    /// <param name="translationReserve">The translation reserve.</param>
    /// <param name="consolidationDifference">The consolidation difference.</param>
    /// <param name="equityMethodResult">The result of the entities carried at equity.</param>
    /// <param name="equityMethodReserve">The reserve of the entities carried at equity.</param>
    public void SetAccountCodes(string translationReserve, string consolidationDifference, string equityMethodResult, string equityMethodReserve)
    {
        TranslationReserveCode = CatalogText.Required(translationReserve, CodeMaxLength, nameof(translationReserve));
        ConsolidationDifferenceCode = CatalogText.Required(consolidationDifference, CodeMaxLength, nameof(consolidationDifference));
        EquityMethodResultCode = CatalogText.Required(equityMethodResult, CodeMaxLength, nameof(equityMethodResult));
        EquityMethodReserveCode = CatalogText.Required(equityMethodReserve, CodeMaxLength, nameof(equityMethodReserve));
    }

    /// <summary>
    /// Sets the accounting policies of the consolidation.
    /// </summary>
    /// <param name="eliminationDifferencePolicy">The policy of the elimination differences.</param>
    /// <param name="goodwillMethod">The goodwill method.</param>
    /// <param name="fairValueFirstYearRule">The rule of the fair value adjustments of the first year.</param>
    /// <param name="goodwillTranslation">The translation of the goodwill.</param>
    /// <param name="negativeGoodwillTreatment">The treatment of a negative goodwill.</param>
    public void SetPolicies(string eliminationDifferencePolicy, string goodwillMethod, string fairValueFirstYearRule, string goodwillTranslation, string negativeGoodwillTreatment)
    {
        EliminationDifferencePolicy = ConsolidationVocabulary.Require(ConsolidationVocabulary.EliminationDifferencePolicies, eliminationDifferencePolicy, nameof(eliminationDifferencePolicy));
        GoodwillMethod = ConsolidationVocabulary.Require(ConsolidationVocabulary.GoodwillMethods, goodwillMethod, nameof(goodwillMethod));
        FairValueFirstYearRule = ConsolidationVocabulary.Require(ConsolidationVocabulary.FairValueFirstYearRules, fairValueFirstYearRule, nameof(fairValueFirstYearRule));
        GoodwillTranslation = ConsolidationVocabulary.Require(ConsolidationVocabulary.GoodwillTranslations, goodwillTranslation, nameof(goodwillTranslation));
        NegativeGoodwillTreatment = ConsolidationVocabulary.Require(ConsolidationVocabulary.NegativeGoodwillTreatments, negativeGoodwillTreatment, nameof(negativeGoodwillTreatment));
    }

    /// <summary>
    /// Sets the years over which the goodwill is amortised.
    /// </summary>
    /// <param name="years">The years from 1 to 100, or <see langword="null"/> for none.</param>
    /// <exception cref="ArgumentOutOfRangeException">The years are not from 1 to 100.</exception>
    public void SetGoodwillAmortisationYears(int? years) =>
        GoodwillAmortisationYears = years is null or (>= 1 and <= MaxAmortisationYears)
            ? years
            : throw new ArgumentOutOfRangeException(nameof(years), years, "The amortisation is 1 to 100 years.");

    /// <summary>
    /// Sets the treatment of the unrealised profit of the intragroup transactions.
    /// </summary>
    /// <param name="deferredTax">Whether deferred taxes are recognised on the eliminated profit.</param>
    /// <param name="taxRate">The tax rate in percent from 0 to 100, or <see langword="null"/> for none.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is not from 0 to 100.</exception>
    public void SetUnrealisedProfitTax(bool deferredTax, decimal? taxRate)
    {
        DeferredTaxOnUnrealisedProfit = deferredTax;
        UnrealisedProfitTaxRate = taxRate is null or (>= 0 and <= 100)
            ? taxRate
            : throw new ArgumentOutOfRangeException(nameof(taxRate), taxRate, "The rate is 0 to 100 percent.");
    }

    /// <summary>
    /// Sets whether every account of a member needs a group account mapping.
    /// </summary>
    /// <param name="required">Whether the mapping is required.</param>
    public void SetMappingRequired(bool required) => RequireAccountMapping = required;

    /// <summary>
    /// Sets whether the group can be used for new consolidation runs.
    /// </summary>
    /// <param name="active">Whether the group is active.</param>
    public void SetActive(bool active) => IsActive = active;

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="text">The notes, or <see langword="null"/> for none.</param>
    public void Annotate(string? text) => Notes = CatalogText.Optional(text, NotesMaxLength, nameof(text));

    /// <summary>
    /// Overrides the account codes of synthetic account roles: a blank code puts the default back, a role that does not exist is ignored.
    /// </summary>
    /// <param name="codes">The codes by role.</param>
    public void OverrideSyntheticAccounts(IReadOnlyDictionary<string, string?> codes)
    {
        ArgumentNullException.ThrowIfNull(codes);
        foreach (var (role, code) in codes)
        {
            if (!ConsolidationVocabulary.SyntheticDefaults.ContainsKey(role))
            {
                continue;
            }

            var trimmed = CatalogText.Optional(code, CodeMaxLength, nameof(codes));
            if (trimmed is null)
            {
                _ = _syntheticAccounts.Remove(role);
            }
            else
            {
                _syntheticAccounts[role] = trimmed;
            }
        }
    }

    private static string DefaultCode(string role) =>
        ConsolidationVocabulary.SyntheticDefaults.TryGetValue(role, out var fallback)
            ? fallback
            : throw new ArgumentOutOfRangeException(nameof(role), role, "The synthetic account role does not exist.");

    private static string Currency(string value, string parameterName)
    {
        var code = CatalogText.Required(value, CurrencyLength, parameterName).ToUpperInvariant();
        return code.Length == CurrencyLength && code.All(char.IsAsciiLetterUpper)
            ? code
            : throw new ArgumentException("A currency code has three letters.", parameterName);
    }
}
