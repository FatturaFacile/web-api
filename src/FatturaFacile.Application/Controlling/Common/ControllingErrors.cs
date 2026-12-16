// <copyright file="ControllingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Controlling.Common;

/// <summary>The business errors of the controlling module (the Laravel validation messages on "request" and the 404 of a missing record).</summary>
public static class ControllingErrors
{
    /// <summary>The cost center does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CostCenterNotFound() =>
        new("controlling_cost_center_not_found", "The cost center was not found.", parameters: null);

    /// <summary>The job does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException JobNotFound() =>
        new("controlling_job_not_found", "The job was not found.", parameters: null);

    /// <summary>A cost center with children cannot be deleted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CostCenterHasChildren() =>
        Request("controlling_cost_center_has_children", "A cost center with children cannot be deleted.");

    /// <summary>A cost center cannot be moved under one of its own descendants.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CostCenterCycle() =>
        Request("controlling_cost_center_cycle", "A cost center cannot be moved under one of its own descendants.");

    /// <summary>The allocation rule does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AllocationRuleNotFound() =>
        new("controlling_allocation_rule_not_found", "The allocation rule was not found.", parameters: null);

    /// <summary>The allocation run does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AllocationRunNotFound() =>
        new("controlling_allocation_run_not_found", "The allocation run was not found.", parameters: null);

    /// <summary>The month already holds a posted run.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AllocationAlreadyPosted() =>
        Request("controlling_allocation_already_posted", "An allocation run is already posted for this period: reverse it first.");

    /// <summary>No rule moves anything in the month.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AllocationNothingToAllocate() =>
        Request("controlling_allocation_nothing", "Nothing to allocate for this period.");

    /// <summary>The run was already reversed.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AllocationRunNotPosted() =>
        Request("controlling_allocation_not_posted", "Only a posted allocation run can be reversed.");

    /// <summary>The budget plan does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException BudgetPlanNotFound() =>
        new("controlling_budget_not_found", "The budget was not found.", parameters: null);

    /// <summary>The line does not belong to the plan.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException BudgetLineNotFound() =>
        new("controlling_budget_line_not_found", "The budget line was not found.", parameters: null);

    /// <summary>Only a draft plan changes.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BudgetPlanNotDraft() =>
        Request("controlling_budget_not_draft", "Only a draft plan can be edited.");

    /// <summary>An approved or locked plan stays.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BudgetPlanNotDeletable() =>
        Request("controlling_budget_not_deletable", "An approved or locked plan cannot be deleted.");

    /// <summary>The plan is not in the status the step starts from.</summary>
    /// <param name="from">The status required.</param>
    /// <param name="target">The status asked for.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BudgetPlanTransition(string from, string target) =>
        new(
            "controlling_budget_transition",
            "request",
            $"The plan must be {from} to become {target}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = target });

    /// <summary>A closed month of a rolling forecast holds actuals.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BudgetClosedMonth() =>
        Request("controlling_budget_closed_month", "The closed months of a rolling forecast cannot be changed.");

    /// <summary>A line of the batch has neither months nor an annual total.</summary>
    /// <param name="index">The position of the line.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BudgetLineNeedsAmounts(string index) =>
        new("controlling_budget_line_amounts", $"lines.{index}.annual_total", "A line needs its months or an annual total.");

    /// <summary>The code built for a rolling forecast is taken.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BudgetCodeTaken() =>
        new("controlling_budget_code_taken", "code", "The code has already been taken.");

    private static FieldRuleViolationException Request(string code, string message) =>
        new(code, "request", message);
}
