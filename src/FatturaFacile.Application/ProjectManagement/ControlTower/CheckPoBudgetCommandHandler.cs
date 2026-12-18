// <copyright file="CheckPoBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>
/// Handles <see cref="CheckPoBudgetCommand"/>: the exposure of the node and category (committed, received and actual) plus the
/// order must stay within the revised budget of the latest baseline plus its tolerance; otherwise the order is blocked and a
/// derogation request for the overrun is opened.
/// </summary>
/// <param name="book">The projects.</param>
/// <param name="budgets">The baseline budgets.</param>
/// <param name="lines">The baseline cost lines.</param>
/// <param name="commitments">The cost commitments.</param>
/// <param name="derogations">The derogations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CheckPoBudgetCommandHandler(
    ProjectBook book,
    IRepository<PrjBaselineBudget> budgets,
    IRepository<PrjBaselineWbsCostLine> lines,
    IRepository<PrjCostCommitment> commitments,
    IRepository<PrjPoBudgetDerogation> derogations,
    IUnitOfWork unitOfWork) : IRequestHandler<CheckPoBudgetCommand, PoBudgetCheckDto>
{
    /// <inheritdoc/>
    public Task<PoBudgetCheckDto> Handle(CheckPoBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PoBudgetCheckDto> HandleCoreAsync(CheckPoBudgetCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var node = request.WbsNodeId.Value!.Value;
        var category = request.CostCategory.Value!;
        var amount = request.Amount.Value!.Value;
        var budget = (await budgets.ListAsync(b => b.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(b => b.VersionNumber).FirstOrDefault();
        var tolerance = budget?.TolerancePct ?? 0m;
        var line = budget is null
            ? null
            : (await lines.ListAsync(l => l.BaselineBudgetId == budget.Id && l.WbsNodeId == node && l.CostCategory == category, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var authorized = line?.RevisedBudget ?? 0m;
        var limit = FinancialEvm.Round(authorized * (1m + (tolerance / 100m)));
        var commitment = (await commitments.ListAsync(c => c.ProjectId == project.Id && c.WbsNodeId == node && c.CostCategory == category, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var exposure = commitment is null ? 0m : commitment.CommittedUninvoicedAmount + commitment.ReceivedUninvoicedAccrualAmount + commitment.ActualInvoicedOrLaborAmount;
        var projected = FinancialEvm.Round(exposure + Math.Max(0m, amount));
        if (projected <= limit)
        {
            return new PoBudgetCheckDto { Allowed = true, Status = "approved", AuthorizedBudget = authorized, ToleranceLimit = limit, CurrentExposure = exposure, ProjectedExposure = projected };
        }

        var overrun = FinancialEvm.Round(projected - limit);
        var derogation = new PrjPoBudgetDerogation
        {
            ProjectId = project.Id,
            WbsNodeId = node,
            PurchaseOrderId = request.PurchaseOrderId.Value!.Value,
            CostCategory = category,
            RequestedAmount = FinancialEvm.Round(amount),
            AuthorizedBudget = FinancialEvm.Round(authorized),
            CurrentExposure = FinancialEvm.Round(exposure),
            OverrunAmount = overrun,
            Status = PrjLedgerVocabulary.DerogationPending,
        };
        derogation.AssignCompany(project.CompanyId);
        await derogations.AddAsync(derogation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PoBudgetCheckDto
        {
            Allowed = false,
            Status = "blocked_budget_overrun",
            AuthorizedBudget = authorized,
            ToleranceLimit = limit,
            CurrentExposure = exposure,
            ProjectedExposure = projected,
            OverrunAmount = overrun,
            DerogationId = derogation.Id,
        };
    }
}
