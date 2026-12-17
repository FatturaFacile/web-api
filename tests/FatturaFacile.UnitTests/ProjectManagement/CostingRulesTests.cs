// <copyright file="CostingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Costing;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The format rules and figures of project costing.</summary>
public sealed class CostingRulesTests
{
    /// <summary>A percentage is bounded and absent without a whole.</summary>
    [Fact]
    public void Percent_IsBounded()
    {
        Assert.Null(CostFigures.Percent(1m, 0m));
        Assert.Equal(33.33m, CostFigures.Percent(1m, 3m));
        Assert.Equal(-999.99m, CostFigures.Percent(-1000m, 1m));
        Assert.Equal(0.13m, CostFigures.Amount(0.125m));
    }

    /// <summary>Empty requests name the required fields.</summary>
    [Fact]
    public void EmptyRequests_NameRequiredFields()
    {
        var failures = new List<ValidationFailure>();

        CostingRules.Budget(failures, new SaveBudgetCommand());
        CostingRules.Cost(failures, new RecordCostCommand());
        CostingRules.Expense(failures, new RecordExpenseCommand(), new DateOnly(2026, 1, 1));
        CostingRules.ChangeOrder(failures, new CreateChangeOrderCommand());
        CostingRules.Reason(failures, default);

        var fields = failures.Select(f => f.PropertyName).ToHashSet(StringComparer.Ordinal);
        Assert.Superset(
            new HashSet<string>(StringComparer.Ordinal) { "total_revenue_budget", "cost_category", "expense_category", "order_number", "reason" },
            fields);
    }

    /// <summary>Reserved sources, short reasons, long lists and schedules out of range are refused.</summary>
    [Fact]
    public void LimitsAreEnforced()
    {
        var failures = new List<ValidationFailure>();

        CostingRules.Cost(failures, new RecordCostCommand
        {
            CostSourceType = new Optional<string?>("Timesheet"),
            Allocations = [.. Enumerable.Repeat(new AllocationInput(), 51)],
        });
        CostingRules.ChangeOrder(failures, new CreateChangeOrderCommand { ScheduleImpactDays = new Optional<int?>(4000) });
        CostingRules.Reason(failures, new Optional<string?>("no"));

        foreach (var field in new[] { "cost_source_type", "allocations", "allocations.0.task_id", "schedule_impact_days", "reason" })
        {
            Assert.Contains(failures, f => string.Equals(f.PropertyName, field, StringComparison.Ordinal));
        }
    }
}
