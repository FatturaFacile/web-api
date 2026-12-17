// <copyright file="CostingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The failures of budgets, costs and change orders.</summary>
public static class CostingErrors
{
    /// <summary>The project has no budget.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException BudgetNotFound() => new("prj_budget_not_found", "Budget not found.", parameters: null);

    /// <summary>The expense does not exist.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException ExpenseNotFound() => new("prj_expense_not_found", "Expense not found.", parameters: null);

    /// <summary>The change order does not exist.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException ChangeOrderNotFound() => new("prj_change_order_not_found", "Change order not found.", parameters: null);

    /// <summary>Only a draft budget is decided.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException BudgetNotDraft(string status) => new("prj_budget_not_draft", $"The budget is {status}: only a draft budget can be approved or rejected.", Values(status));

    /// <summary>Only an approved budget is baselined again.</summary>
    /// <returns>The failure.</returns>
    public static ConflictException BudgetNotApproved() => new("prj_budget_not_approved", "Only an approved budget can be re-baselined: approve it first.");

    /// <summary>A closed project takes no costs.</summary>
    /// <param name="number">The project number.</param>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException ProjectClosedForCosts(string number, string status) => new(
        "prj_cost_project_closed",
        $"Project {number} is {status}: no further costs can be booked.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>Only pending entries are decided.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException OnlyPending(string status) => new("prj_cost_not_pending", $"Cost entry is {status}, only pending entries can be decided.", Values(status));

    /// <summary>The task belongs to another project.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException TaskNotInProject(string field) => new("prj_cost_task_not_in_project", field, "The task does not belong to the project.");

    /// <summary>An allocation names an unknown task.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException AllocationNeedsTask() => new("prj_allocation_needs_task", "allocations", "Every allocation must point to a task of the project.");

    /// <summary>The percentages do not add up.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException AllocationNotWhole() => new("prj_allocation_not_100", "allocations", "The allocation percentages must add up to 100.");

    /// <summary>The number is taken.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException ChangeNumberUsed() => new("prj_change_number_used", "order_number", "This change order number is already used on the project.");

    /// <summary>The lines do not add up to the cost impact.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException CostImpactMismatch() => new("prj_cost_impact_mismatch", "cost_impact_amount", "The cost impact must equal the sum of the cost deltas of the lines.");

    /// <summary>The lines do not add up to the revenue impact.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException RevenueImpactMismatch() => new("prj_revenue_impact_mismatch", "revenue_impact_amount", "The revenue impact must equal the sum of the revenue deltas of the lines.");

    /// <summary>The change order was decided before.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException ChangeAlreadyDecided(string status) => new("prj_change_decided", $"Change order is {status}: it was already decided.", Values(status));

    /// <summary>Costs are booked: the project stays.</summary>
    /// <returns>The failure.</returns>
    public static ConflictException ProjectHasCosts() => new("prj_project_has_costs", "Costs are booked on the project: it cannot be deleted.");

    /// <summary>Costs are booked: the task stays.</summary>
    /// <returns>The failure.</returns>
    public static ConflictException TaskHasCosts() => new("prj_task_has_costs", "Costs are booked on this task: it cannot be deleted.");

    /// <summary>Costs are booked: the recognition method stays.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException RecognitionLocked() => new("prj_recognition_locked", "revenue_recognition_method", "The recognition method cannot change once costs are booked on the project.");

    private static Dictionary<string, object?> Values(string status) => new(StringComparer.Ordinal) { ["status"] = status };
}
