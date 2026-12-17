// <copyright file="CostingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The format rules of budgets, costs, expenses and change orders.</summary>
public static class CostingRules
{
    private const decimal MaxAmount = 999_999_999_999m;
    private const decimal MaxUnitCost = 9_999_999_999m;
    private const decimal MaxQuantity = 99_999_999m;

    /// <summary>Checks a budget.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void Budget(ICollection<ValidationFailure> failures, SaveBudgetCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Amount(failures, "total_revenue_budget", command.TotalRevenueBudget, Presence.Required, 0m, MaxAmount);
        ContractRules.Amount(failures, "labour_budget", command.LabourBudget, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "material_budget", command.MaterialBudget, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "supplier_budget", command.SupplierBudget, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "fleet_budget", command.FleetBudget, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "expense_budget", command.ExpenseBudget, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "contingency_budget", command.ContingencyBudget, Presence.Optional, 0m, MaxAmount);
        ContractRules.Text(failures, "revision_reason", command.RevisionReason, Presence.Optional, 1000);
        Count(failures, "lines", command.Lines.Count, 500);
        foreach (var (line, index) in command.Lines.Select((line, index) => (line, index)))
        {
            var at = At("lines", index);
            ContractRules.OneOf(failures, at + "cost_category", line.CostCategory, Presence.Required, PrjCostVocabulary.BudgetCategories);
            ContractRules.Text(failures, at + "description", line.Description, Presence.Required, 255);
            ContractRules.Amount(failures, at + "planned_quantity", line.PlannedQuantity, Presence.Required, 0m, MaxQuantity, minExclusive: true);
            ContractRules.Amount(failures, at + "planned_unit_cost", line.PlannedUnitCost, Presence.Required, 0m, MaxUnitCost);
            ContractRules.Amount(failures, at + "planned_total_cost", line.PlannedTotalCost, Presence.Optional, 0m, MaxAmount);
            ContractRules.Amount(failures, at + "planned_revenue_amount", line.PlannedRevenueAmount, Presence.Optional, 0m, MaxAmount);
        }
    }

    /// <summary>Checks a manual cost.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void Cost(ICollection<ValidationFailure> failures, RecordCostCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.OneOf(failures, "cost_category", command.CostCategory, Presence.Required, PrjCostVocabulary.CostCategories);
        ContractRules.Text(failures, "cost_source_type", command.CostSourceType, Presence.Required, 100);
        if (string.Equals(command.CostSourceType.Value, PrjCostVocabulary.ExpenseSource, StringComparison.Ordinal)
            || string.Equals(command.CostSourceType.Value, PrjCostVocabulary.TimesheetSource, StringComparison.Ordinal))
        {
            ContractRules.Add(failures, "cost_source_type", "The selected cost source type is invalid.");
        }

        _ = ContractRules.Filled(failures, "cost_source_id", command.CostSourceId, Presence.Required);
        ContractRules.Text(failures, "description", command.Description, Presence.Optional, 255);
        ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, MaxQuantity, minExclusive: true);
        ContractRules.Amount(failures, "unit_cost", command.UnitCost, Presence.Required, 0m, MaxUnitCost);
        ContractRules.Amount(failures, "total_cost", command.TotalCost, Presence.Optional, 0m, MaxAmount);
        _ = ContractRules.Filled(failures, "incurred_date", command.IncurredDate, Presence.Required);
        ContractRules.Text(failures, "uom", command.Uom, Presence.Optional, 20);
        Count(failures, "allocations", command.Allocations.Count, 50);
        foreach (var (share, index) in command.Allocations.Select((share, index) => (share, index)))
        {
            var at = At("allocations", index);
            _ = ContractRules.Filled(failures, at + "task_id", share.TaskId, Presence.Required);
            ContractRules.Amount(failures, at + "percentage", share.Percentage, Presence.Required, 0m, 100m, minExclusive: true);
        }
    }

    /// <summary>Checks an expense.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    /// <param name="today">Today.</param>
    public static void Expense(ICollection<ValidationFailure> failures, RecordExpenseCommand command, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.OneOf(failures, "expense_category", command.ExpenseCategory, Presence.Required, PrjCostVocabulary.ExpenseTypes);
        ContractRules.Text(failures, "description", command.Description, Presence.Required, 200);
        ContractRules.Amount(failures, "amount", command.Amount, Presence.Required, 0m, MaxUnitCost, minExclusive: true);
        if (ContractRules.Filled(failures, "incurred_date", command.IncurredDate, Presence.Required) && command.IncurredDate.Value > today)
        {
            ContractRules.Add(failures, "incurred_date", "The incurred date field must be a date before or equal to today.");
        }
    }

    /// <summary>Checks a change order.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void ChangeOrder(ICollection<ValidationFailure> failures, CreateChangeOrderCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "order_number", command.OrderNumber, Presence.Required, 100);
        ContractRules.Text(failures, "title", command.Title, Presence.Required, 255);
        ContractRules.Text(failures, "scope_description", command.ScopeDescription, Presence.Required, 5000);
        ContractRules.Amount(failures, "cost_impact_amount", command.CostImpactAmount, Presence.Required, -MaxAmount, MaxAmount);
        ContractRules.Amount(failures, "revenue_impact_amount", command.RevenueImpactAmount, Presence.Optional, -MaxAmount, MaxAmount);
        if (command.ScheduleImpactDays.Value is < -3650 or > 3650)
        {
            ContractRules.Add(failures, "schedule_impact_days", "The schedule impact days field must be between -3650 and 3650.");
        }

        Count(failures, "lines", command.Lines.Count, 200);
        foreach (var (line, index) in command.Lines.Select((line, index) => (line, index)))
        {
            var at = At("lines", index);
            ContractRules.OneOf(failures, at + "cost_category", line.CostCategory, Presence.Required, PrjCostVocabulary.ChangeCategories);
            ContractRules.Text(failures, at + "description", line.Description, Presence.Required, 255);
            ContractRules.Amount(failures, at + "quantity_delta", line.QuantityDelta, Presence.Required, -MaxQuantity, MaxQuantity);
            ContractRules.Amount(failures, at + "unit_cost_delta", line.UnitCostDelta, Presence.Required, -MaxUnitCost, MaxUnitCost);
            ContractRules.Amount(failures, at + "total_cost_delta", line.TotalCostDelta, Presence.Required, -MaxAmount, MaxAmount);
            ContractRules.Amount(failures, at + "revenue_delta", line.RevenueDelta, Presence.Optional, -MaxAmount, MaxAmount);
        }
    }

    /// <summary>Checks the reason of a rejection.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="sent">The reason.</param>
    public static void Reason(ICollection<ValidationFailure> failures, Optional<string?> sent)
    {
        ContractRules.Text(failures, "reason", sent, Presence.Required, 1000);
        if (sent.Value is { Length: < 3 })
        {
            ContractRules.Add(failures, "reason", "The reason field must be at least 3 characters.");
        }
    }

    private static string At(string list, int index) => list + "." + index.ToString(CultureInfo.InvariantCulture) + ".";

    private static void Count(ICollection<ValidationFailure> failures, string field, int items, int max)
    {
        if (items > max)
        {
            ContractRules.Add(failures, field, "The " + field + " field must not have more than " + max.ToString(CultureInfo.InvariantCulture) + " items.");
        }
    }
}
