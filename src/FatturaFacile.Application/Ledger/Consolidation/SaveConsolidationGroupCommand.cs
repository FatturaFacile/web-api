// <copyright file="SaveConsolidationGroupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Creates a consolidation group ("POST /api/v1/general-ledger/consolidation/groups") or changes the supplied fields of one
/// ("PUT /api/v1/general-ledger/consolidation/groups/{id}"), like Laravel "StoreConsolidationGroupRequest" and
/// "UpdateConsolidationGroupRequest". On a creation the name and the currency are required and a blank field takes its default; on a
/// change only the fields that were sent are checked and applied.
/// </summary>
/// <param name="Id">The group to change, or <see langword="null"/> to create one.</param>
public sealed record SaveConsolidationGroupCommand(Guid? Id = null) : ICommand<ConsolidationGroupDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the name (at most 190 characters, unique among the live groups of the tenant).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the group currency (three letters).
    /// </summary>
    public Optional<string?> GroupCurrency { get; init; }

    /// <summary>
    /// Gets the code of the translation reserve account (at most 40 characters).
    /// </summary>
    public Optional<string?> TranslationReserveCode { get; init; }

    /// <summary>
    /// Gets the code of the consolidation difference account (at most 40 characters).
    /// </summary>
    public Optional<string?> ConsolidationDifferenceCode { get; init; }

    /// <summary>
    /// Gets the code of the equity method result account (at most 40 characters).
    /// </summary>
    public Optional<string?> EquityMethodResultCode { get; init; }

    /// <summary>
    /// Gets the code of the equity method reserve account (at most 40 characters).
    /// </summary>
    public Optional<string?> EquityMethodReserveCode { get; init; }

    /// <summary>
    /// Gets the policy of the elimination differences: keep_difference or post_to_difference_account.
    /// </summary>
    public Optional<string?> EliminationDifferencePolicy { get; init; }

    /// <summary>
    /// Gets the goodwill method: none, straight_line or impairment_only.
    /// </summary>
    public Optional<string?> GoodwillMethod { get; init; }

    /// <summary>
    /// Gets the years of the goodwill amortisation (1 to 100); null clears them.
    /// </summary>
    public Optional<int?> GoodwillAmortisationYears { get; init; }

    /// <summary>
    /// Gets a value indicating whether every account of a member needs a group account mapping.
    /// </summary>
    public Optional<bool?> RequireAccountMapping { get; init; }

    /// <summary>
    /// Gets the account codes of the synthetic account roles; a blank code puts the default back.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> SyntheticAccounts { get; init; }

    /// <summary>
    /// Gets a value indicating whether deferred taxes are recognised on the unrealised profit.
    /// </summary>
    public Optional<bool?> DeferredTaxOnUnrealisedProfit { get; init; }

    /// <summary>
    /// Gets the tax rate of the unrealised profit in percent (0 to 100, at most four decimals); null clears it.
    /// </summary>
    public Optional<decimal?> UnrealisedProfitTaxRate { get; init; }

    /// <summary>
    /// Gets the rule of the fair value adjustments of the first year: pro_rata or full_year.
    /// </summary>
    public Optional<string?> FairValueFirstYearRule { get; init; }

    /// <summary>
    /// Gets the treatment of a negative goodwill: consolidation_reserve or immediate_income.
    /// </summary>
    public Optional<string?> NegativeGoodwillTreatment { get; init; }

    /// <summary>
    /// Gets the translation of the goodwill: historical or closing.
    /// </summary>
    public Optional<string?> GoodwillTranslation { get; init; }

    /// <summary>
    /// Gets a value indicating whether the group is active (a change only).
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the notes (at most 5000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
