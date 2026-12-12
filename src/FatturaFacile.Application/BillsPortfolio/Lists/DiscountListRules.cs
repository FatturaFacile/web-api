// <copyright file="DiscountListRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The rules a list, its simulation and a cheque deposit share (Laravel "PortfolioRules::listRules").</summary>
public static class DiscountListRules
{
    private const int MaxEffects = 500;
    private const int MaxValueDays = 30;
    private const decimal MaxPercentage = 100m;
    private const decimal MaxFixedCommission = 100_000m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The request.</param>
    /// <param name="withType">Whether the list type is read.</param>
    public static void Check(ICollection<ValidationFailure> failures, DiscountListRequest body, bool withType)
    {
        ArgumentNullException.ThrowIfNull(body);
        if (withType)
        {
            ContractRules.OneOf(failures, "list_type", body.ListType, Presence.Required, ListTypes.All);
        }

        _ = ContractRules.Filled(failures, "company_bank_account_id", body.CompanyBankAccountId, Presence.Required);
        var ids = body.EffectIds.Value ?? [];
        if (ids.Count == 0)
        {
            ContractRules.Add(failures, "effect_ids", "The effect ids field is required.");
        }
        else if (ids.Count > MaxEffects)
        {
            ContractRules.Add(failures, "effect_ids", "The effect ids field must not have more than 500 items.");
        }

        CheckIds(failures, ids);
        ContractRules.Amount(failures, "discount_rate_percentage", body.DiscountRatePercentage, Presence.Optional, 0m, MaxPercentage);
        ContractRules.Amount(failures, "advance_percentage", body.AdvancePercentage, Presence.Optional, 1m, MaxPercentage);
        ClmValidation.Whole(failures, "value_days", body.ValueDays, Presence.Optional, 0, MaxValueDays);
        ContractRules.Amount(failures, "commission_percentage", body.CommissionPercentage, Presence.Optional, 0m, MaxPercentage);
        ContractRules.Amount(failures, "commission_fixed_per_effect", body.CommissionFixedPerEffect, Presence.Optional, 0m, MaxFixedCommission);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
    }

    /// <summary>Checks that the listed values are distinct identifiers.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="ids">The values.</param>
    public static void CheckIds(ICollection<ValidationFailure> failures, IReadOnlyList<string> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Any(id => !Guid.TryParse(id, out _)) || ids.ToHashSet(StringComparer.OrdinalIgnoreCase).Count != ids.Count)
        {
            ContractRules.Add(failures, "effect_ids", "The effect ids must be distinct identifiers.");
        }
    }

    /// <summary>Checks that the bank account and the effects belong to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The request.</param>
    /// <param name="banks">The bank accounts.</param>
    /// <param name="effects">The effects.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task CheckLookupsAsync(
        ICollection<ValidationFailure> failures,
        DiscountListRequest body,
        IRepository<BankAccount> banks,
        IRepository<PortfolioEffect> effects,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(banks);
        return CheckLookupsCoreAsync(failures, body, banks, effects, cancellationToken);
    }

    /// <summary>Checks that the effects belong to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="ids">The effects.</param>
    /// <param name="effects">The repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task CheckEffectsAsync(ICollection<ValidationFailure> failures, IReadOnlyList<string> ids, IRepository<PortfolioEffect> effects, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        ArgumentNullException.ThrowIfNull(effects);
        return CheckEffectsCoreAsync(failures, ids, effects, cancellationToken);
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, DiscountListRequest body, IRepository<BankAccount> banks, IRepository<PortfolioEffect> effects, CancellationToken cancellationToken)
    {
        if (body.CompanyBankAccountId.Value is { } bank && !await banks.AnyAsync(b => b.Id == bank, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "company_bank_account_id", "The selected company bank account id is invalid.");
        }

        await CheckEffectsAsync(failures, body.EffectIds.Value ?? [], effects, cancellationToken).ConfigureAwait(false);
    }

    private static async Task CheckEffectsCoreAsync(ICollection<ValidationFailure> failures, IReadOnlyList<string> ids, IRepository<PortfolioEffect> effects, CancellationToken cancellationToken)
    {
        var parsed = ids.Select(id => Guid.TryParse(id, out var key) ? key : Guid.Empty).Where(key => key != Guid.Empty).Distinct().ToList();
        if (parsed.Count > 0 && parsed.Count <= MaxEffects && await effects.CountAsync(e => parsed.Contains(e.Id), cancellationToken).ConfigureAwait(false) != parsed.Count)
        {
            ContractRules.Add(failures, "effect_ids", "The selected effect ids are invalid.");
        }
    }
}
