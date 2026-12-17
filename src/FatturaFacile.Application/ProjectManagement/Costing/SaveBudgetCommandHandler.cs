// <copyright file="SaveBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="SaveBudgetCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="projects">The projects.</param>
/// <param name="book">The book.</param>
/// <param name="journal">The journal.</param>
/// <param name="budgets">The budgets.</param>
/// <param name="lines">The lines.</param>
/// <param name="phases">The phases.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class SaveBudgetCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    BudgetBook book,
    PrjJournal journal,
    IRepository<PrjBudget> budgets,
    IRepository<PrjBudgetLine> lines,
    IRepository<PrjPhase> phases,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveBudgetCommand, BudgetDto>
{
    /// <inheritdoc/>
    public Task<BudgetDto> Handle(SaveBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetDto> HandleCoreAsync(SaveBudgetCommand request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        TaskBook.EnsureOpen(project);
        foreach (var phase in request.Lines.Select(l => l.PhaseId.Value).OfType<Guid>().Distinct().ToList())
        {
            if (!await phases.AnyAsync(p => p.Id == phase && p.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
            {
                throw PrjErrors.PhaseNotInProject();
            }
        }

        var budget = await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        if (budget is null)
        {
            budget = new PrjBudget { ProjectId = project.Id };
            budget.AssignCompany(project.CompanyId);
            await budgets.AddAsync(budget, cancellationToken).ConfigureAwait(false);
        }

        budget.Status = PrjCostVocabulary.BudgetDraft;
        budget.ApprovedBy = null;
        budget.ApprovedAt = null;
        budget.TotalRevenueBudget = CostFigures.Amount(request.TotalRevenueBudget.Value ?? 0m);
        budget.LabourBudget = CostFigures.Amount(request.LabourBudget.Value ?? 0m);
        budget.MaterialBudget = CostFigures.Amount(request.MaterialBudget.Value ?? 0m);
        budget.SupplierBudget = CostFigures.Amount(request.SupplierBudget.Value ?? 0m);
        budget.FleetBudget = CostFigures.Amount(request.FleetBudget.Value ?? 0m);
        budget.ExpenseBudget = CostFigures.Amount(request.ExpenseBudget.Value ?? 0m);
        budget.ContingencyBudget = CostFigures.Amount(request.ContingencyBudget.Value ?? 0m);
        budget.TotalCostBudget = budget.LabourBudget + budget.MaterialBudget + budget.SupplierBudget + budget.FleetBudget + budget.ExpenseBudget + budget.ContingencyBudget;
        BudgetBook.SetMargin(budget);

        if (request.Lines.Count > 0)
        {
            foreach (var old in await lines.ListAsync(l => l.BudgetId == budget.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(old);
            }

            foreach (var input in request.Lines)
            {
                var quantity = input.PlannedQuantity.Value!.Value;
                var unit = input.PlannedUnitCost.Value!.Value;
                var line = new PrjBudgetLine
                {
                    BudgetId = budget.Id,
                    PhaseId = input.PhaseId.Value,
                    CostCategory = input.CostCategory.Value!,
                    Description = input.Description.Value!,
                    PlannedQuantity = CostFigures.Unit(quantity),
                    PlannedUnitCost = CostFigures.Unit(unit),
                    PlannedTotalCost = CostFigures.Amount(input.PlannedTotalCost.Value ?? (quantity * unit)),
                    PlannedRevenueAmount = CostFigures.Amount(input.PlannedRevenueAmount.Value ?? 0m),
                };
                line.AssignCompany(project.CompanyId);
                await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            }
        }

        await journal.RecordAsync(
            project,
            "budget_defined",
            "Budget revised",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["total_cost_budget"] = budget.TotalCostBudget, ["total_revenue_budget"] = budget.TotalRevenueBudget },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(budget, includeReport: false, cancellationToken).ConfigureAwait(false);
    }
}
