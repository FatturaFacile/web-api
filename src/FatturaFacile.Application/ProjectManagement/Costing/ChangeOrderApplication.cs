// <copyright file="ChangeOrderApplication.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Applies an approved change order to the contract value, the schedule and the budget.</summary>
/// <param name="book">The budgets.</param>
/// <param name="lines">The budget lines.</param>
/// <param name="costing">The job costing.</param>
/// <param name="journal">The audit journal.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeOrderApplication(BudgetBook book, IRepository<PrjBudgetLine> lines, ProjectCosting costing, PrjJournal journal, IUnitOfWork unitOfWork)
{
    /// <summary>Applies the change. The changes are saved by the caller.</summary>
    /// <param name="project">The project.</param>
    /// <param name="order">The change order.</param>
    /// <param name="changes">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(PrjProject project, PrjChangeOrder order, IReadOnlyList<PrjChangeOrderLine> changes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(changes);
        return ApplyCoreAsync(project, order, changes, cancellationToken);
    }

    private static void Move(PrjBudget budget, string category, decimal delta)
    {
        switch (category)
        {
            case "labour":
                budget.LabourBudget += delta;
                break;
            case "material":
                budget.MaterialBudget += delta;
                break;
            case "supplier":
                budget.SupplierBudget += delta;
                break;
            case "fleet" or "equipment":
                budget.FleetBudget += delta;
                break;
            case "expense":
                budget.ExpenseBudget += delta;
                break;
            default:
                budget.ContingencyBudget += delta;
                break;
        }
    }

    private async Task ApplyCoreAsync(PrjProject project, PrjChangeOrder order, IReadOnlyList<PrjChangeOrderLine> changes, CancellationToken cancellationToken)
    {
        var before = new Dictionary<string, object?>(StringComparer.Ordinal) { ["contract_value"] = project.ContractValue, ["planned_end_date"] = project.PlannedEndDate };
        project.ContractValue += order.RevenueImpactAmount;
        project.PlannedEndDate = project.PlannedEndDate.AddDays(order.ScheduleImpactDays);

        var budget = await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        if (budget is not null)
        {
            await AmendAsync(budget, order, changes, cancellationToken).ConfigureAwait(false);
        }

        await costing.RollupAsync(project, cancellationToken).ConfigureAwait(false);
        await journal.RecordAsync(
            project,
            "change_order_applied",
            $"Change order {order.OrderNumber} applied",
            before,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["contract_value"] = project.ContractValue, ["planned_end_date"] = project.PlannedEndDate },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task AmendAsync(PrjBudget budget, PrjChangeOrder order, IReadOnlyList<PrjChangeOrderLine> changes, CancellationToken cancellationToken)
    {
        var current = (await lines.ListAsync(l => l.BudgetId == budget.Id, cancellationToken).ConfigureAwait(false)).ToList();
        if (changes.Count == 0)
        {
            budget.ContingencyBudget += order.CostImpactAmount;
        }

        foreach (var change in changes)
        {
            Move(budget, change.CostCategory, change.TotalCostDelta);
            var description = $"[CO {order.OrderNumber}] {change.Description}";
            var line = new PrjBudgetLine
            {
                BudgetId = budget.Id,
                CostCategory = change.CostCategory,
                Description = description.Length > 300 ? description[..300] : description,
                PlannedQuantity = change.QuantityDelta,
                PlannedUnitCost = change.UnitCostDelta,
                PlannedTotalCost = change.TotalCostDelta,
                PlannedRevenueAmount = change.RevenueDelta,
            };
            line.AssignCompany(budget.CompanyId);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            current.Add(line);
        }

        budget.TotalCostBudget += order.CostImpactAmount;
        budget.TotalRevenueBudget += order.RevenueImpactAmount;
        BudgetBook.SetMargin(budget);
        await book.AddVersionAsync(budget, current, $"Change order {order.OrderNumber}", baseline: false, cancellationToken).ConfigureAwait(false);
    }
}
