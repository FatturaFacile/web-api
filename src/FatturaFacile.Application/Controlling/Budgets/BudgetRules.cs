// <copyright file="BudgetRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Controlling;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>The rules of the budget forms and the copy of their fields to a plan.</summary>
public static class BudgetRules
{
    /// <summary>The longest code.</summary>
    public const int CodeLength = 40;

    /// <summary>The longest name.</summary>
    public const int NameLength = 160;

    /// <summary>Checks the fields of a plan.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, BudgetPlanFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        CheckCodeAndName(failures, body.Code, body.Name);
        ClmValidation.Whole(failures, "fiscal_year", body.FiscalYear, Presence.Required, 2000, 2100);
        ContractRules.OneOf(failures, "plan_type", body.PlanType, Presence.Optional, BudgetContract.Types);
        ClmValidation.ExactLength(failures, "currency_code", body.CurrencyCode, Presence.Optional, 3);
        ClmValidation.Whole(failures, "cutoff_month", body.CutoffMonth, Presence.Optional, 1, 12);
    }

    /// <summary>Checks a required code and name.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="code">The code.</param>
    /// <param name="name">The name.</param>
    public static void CheckCodeAndName(ICollection<ValidationFailure> failures, Messaging.Optional<string?> code, Messaging.Optional<string?> name)
    {
        ContractRules.Text(failures, "code", code, Presence.Required, CodeLength);
        ContractRules.Text(failures, "name", name, Presence.Required, NameLength);
    }

    /// <summary>Reports a code already used by another plan.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="code">The code.</param>
    /// <param name="exceptId">The plan being changed.</param>
    /// <param name="store">The plans.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static Task CheckCodeFreeAsync(ICollection<ValidationFailure> failures, string? code, Guid? exceptId, BudgetPlanStore store, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(store);
        return CheckCodeFreeCoreAsync(failures, code, exceptId, store, cancellationToken);
    }

    /// <summary>Copies the fields that were sent to a plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(ControllingBudgetPlan plan, BudgetPlanFields body)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(body);
        plan.Code = body.Code.Value!;
        plan.Name = body.Name.Value!;
        plan.FiscalYear = body.FiscalYear.Value!.Value;
        plan.PlanType = body.PlanType.Value ?? plan.PlanType;
        plan.CurrencyCode = body.CurrencyCode.Value?.ToUpperInvariant() ?? plan.CurrencyCode;
        if (body.CutoffMonth.HasValue)
        {
            plan.CutoffMonth = body.CutoffMonth.Value;
        }

        if (body.Notes.HasValue)
        {
            plan.Notes = body.Notes.Value;
        }
    }

    private static async Task CheckCodeFreeCoreAsync(ICollection<ValidationFailure> failures, string? code, Guid? exceptId, BudgetPlanStore store, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(code) && code.Length <= CodeLength && await store.CodeTakenAsync(code, exceptId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
