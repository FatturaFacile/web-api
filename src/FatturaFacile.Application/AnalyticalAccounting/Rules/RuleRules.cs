// <copyright file="RuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FluentValidation.Results;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>The rules of a derivation rule form (Laravel "DerivationRuleRequest") and the copy of its fields to a rule.</summary>
public static class RuleRules
{
    private const int MaxPriority = 100_000;
    private static readonly string[] CounterpartyTypes = ["customer", "supplier", "employee"];

    /// <summary>Checks the fields that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, RuleFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, 160);
        ClmValidation.Whole(failures, "priority", body.Priority, Presence.Required, 0, MaxPriority);
        ClmValidation.NotBefore(failures, "valid_to", body.ValidTo.Value, body.ValidFrom.Value, "valid_from");
        ContractRules.Text(failures, "journal_type", body.JournalType, Presence.Optional, 40);
        ContractRules.OneOf(failures, "counterparty_type", body.CounterpartyType, Presence.Optional, CounterpartyTypes);
        ContractRules.OneOf(failures, "cost_element_type", body.CostElementType, Presence.Optional, AnalyticalContract.CostElementTypes);
        if (!HasCriterion(body))
        {
            ContractRules.Add(failures, "criteria", "At least one match criterion is required.");
        }

        if (!HasTarget(body))
        {
            ContractRules.Add(failures, "targets", "At least one target dimension is required.");
        }
    }

    /// <summary>Checks the centers the rule derives.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, RuleFields body, CenterLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckLookupsCoreAsync(failures, body, lookups, cancellationToken);
    }

    /// <summary>Copies the fields that were sent to a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(AnalyticalDerivationRule rule, RuleFields body)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(body);
        rule.Name = body.Name.Value!;
        rule.Priority = body.Priority.Value!.Value;
        rule.IsActive = body.IsActive.Value ?? rule.IsActive;
        ApplyWindow(rule, body);
        ApplyCriteria(rule, body);
        ApplyTargets(rule, body);
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, RuleFields body, CenterLookups lookups, CancellationToken cancellationToken)
    {
        if (body.CostCenterId.Value is { } cost && !await lookups.ExistsAsync(cost, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "cost_center_id", "The selected cost center id is invalid.");
        }

        if (body.ProfitCenterId.Value is { } profit && !await lookups.ExistsAsync(profit, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "profit_center_id", "The selected profit center id is invalid.");
        }

        if (body.ProjectId.Value is { } project && !await lookups.ProjectExistsAsync(project, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "project_id", "The selected project id is invalid.");
        }
    }

    private static bool HasCriterion(RuleFields body) =>
        new[]
        {
            body.AccountingCauseId.Value is not null,
            !string.IsNullOrEmpty(body.JournalType.Value),
            body.ProductId.Value is not null,
            body.ProductCategoryId.Value is not null,
            body.AccountId.Value is not null,
            !string.IsNullOrEmpty(body.CounterpartyType.Value),
            body.CounterpartyId.Value is not null,
        }.Any(present => present);

    private static bool HasTarget(RuleFields body) =>
        new[]
        {
            body.CostCenterId.Value is not null,
            body.ProfitCenterId.Value is not null,
            body.ProjectId.Value is not null,
            body.ProductLineId.Value is not null,
            !string.IsNullOrEmpty(body.CostElementType.Value),
        }.Any(present => present);

    private static void ApplyWindow(AnalyticalDerivationRule rule, RuleFields body)
    {
        if (body.ValidFrom.HasValue)
        {
            rule.ValidFrom = body.ValidFrom.Value;
        }

        if (body.ValidTo.HasValue)
        {
            rule.ValidTo = body.ValidTo.Value;
        }
    }

    private static void ApplyCriteria(AnalyticalDerivationRule rule, RuleFields body)
    {
        if (body.AccountingCauseId.HasValue)
        {
            rule.AccountingCauseId = body.AccountingCauseId.Value;
        }

        if (body.JournalType.HasValue)
        {
            rule.JournalType = body.JournalType.Value;
        }

        if (body.ProductId.HasValue)
        {
            rule.ProductId = body.ProductId.Value;
        }

        if (body.ProductCategoryId.HasValue)
        {
            rule.ProductCategoryId = body.ProductCategoryId.Value;
        }

        if (body.AccountId.HasValue)
        {
            rule.AccountId = body.AccountId.Value;
        }

        if (body.CounterpartyType.HasValue)
        {
            rule.CounterpartyType = body.CounterpartyType.Value;
        }

        if (body.CounterpartyId.HasValue)
        {
            rule.CounterpartyId = body.CounterpartyId.Value;
        }
    }

    private static void ApplyTargets(AnalyticalDerivationRule rule, RuleFields body)
    {
        if (body.CostCenterId.HasValue)
        {
            rule.CostCenterId = body.CostCenterId.Value;
        }

        if (body.ProfitCenterId.HasValue)
        {
            rule.ProfitCenterId = body.ProfitCenterId.Value;
        }

        if (body.ProjectId.HasValue)
        {
            rule.ProjectId = body.ProjectId.Value;
        }

        if (body.ProductLineId.HasValue)
        {
            rule.ProductLineId = body.ProductLineId.Value;
        }

        if (body.CostElementType.HasValue)
        {
            rule.CostElementType = body.CostElementType.Value;
        }
    }
}
