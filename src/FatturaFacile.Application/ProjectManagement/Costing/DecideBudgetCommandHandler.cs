// <copyright file="DecideBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="DecideBudgetCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="projects">The projects.</param>
/// <param name="book">The book.</param>
/// <param name="journal">The journal.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DecideBudgetCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    BudgetBook book,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<DecideBudgetCommand, BudgetDto>
{
    /// <inheritdoc/>
    public Task<BudgetDto> Handle(DecideBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetDto> HandleCoreAsync(DecideBudgetCommand request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var budget = await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false) ?? throw CostingErrors.BudgetNotFound();
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var draft = string.Equals(budget.Status, PrjCostVocabulary.BudgetDraft, StringComparison.Ordinal);
        if (request.Decision == BudgetDecision.Baseline)
        {
            if (!string.Equals(budget.Status, PrjCostVocabulary.Approved, StringComparison.Ordinal))
            {
                throw CostingErrors.BudgetNotApproved();
            }

            await book.FreezeAsync(project, budget, "Re-baseline of the approved budget", cancellationToken).ConfigureAwait(false);
        }
        else if (!draft)
        {
            throw CostingErrors.BudgetNotDraft(budget.Status);
        }
        else if (request.Decision == BudgetDecision.Approve)
        {
            await book.FreezeAsync(project, budget, "Baseline frozen upon approval", cancellationToken).ConfigureAwait(false);
        }
        else
        {
            budget.Status = PrjCostVocabulary.Rejected;
            await journal.RecordAsync(project, "budget_rejected", $"Budget rejected: {request.Reason.Value}", before: null, after: null, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(budget, includeReport: false, cancellationToken).ConfigureAwait(false);
    }
}
