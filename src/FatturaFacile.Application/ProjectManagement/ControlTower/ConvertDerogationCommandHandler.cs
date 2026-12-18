// <copyright file="ConvertDerogationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>
/// Handles <see cref="ConvertDerogationCommand"/>: adds the overrun to the approved variations and the revised budget of the
/// baseline cost line of the node and category in the latest baseline (when it has one), then marks the derogation as
/// converted under a new change order reference. A derogation converts only once.
/// </summary>
/// <param name="book">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="derogations">The derogations.</param>
/// <param name="budgets">The baseline budgets.</param>
/// <param name="lines">The baseline cost lines.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ConvertDerogationCommandHandler(
    ProjectBook book,
    PrjAccess access,
    IRepository<PrjPoBudgetDerogation> derogations,
    IRepository<PrjBaselineBudget> budgets,
    IRepository<PrjBaselineWbsCostLine> lines,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<ConvertDerogationCommand, DerogationDto>
{
    /// <inheritdoc/>
    public Task<DerogationDto> Handle(ConvertDerogationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DerogationDto> HandleCoreAsync(ConvertDerogationCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var derogation = (await derogations.ListAsync(d => d.Id == request.DerogationId && d.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EvmErrors.DerogationNotFound();
        if (string.Equals(derogation.Status, PrjLedgerVocabulary.DerogationConverted, StringComparison.Ordinal))
        {
            throw EvmErrors.AlreadyConverted();
        }

        var budget = (await budgets.ListAsync(b => b.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(b => b.VersionNumber).FirstOrDefault();
        if (budget is not null)
        {
            var line = (await lines.ListAsync(l => l.BaselineBudgetId == budget.Id && l.WbsNodeId == derogation.WbsNodeId && l.CostCategory == derogation.CostCategory, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (line is not null)
            {
                line.ApprovedVariations = FinancialEvm.Round(line.ApprovedVariations + derogation.OverrunAmount);
                line.RevisedBudget = FinancialEvm.Round(line.TotalBaselineCost + line.ApprovedVariations);
                lines.Update(line);
            }
        }

        derogation.Status = PrjLedgerVocabulary.DerogationConverted;
        derogation.DecidedBy = currentUser.UserId;
        derogation.DecidedAt = clock.GetUtcNow().UtcDateTime;
        derogation.ChangeOrderId = Guid.NewGuid();
        derogations.Update(derogation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DerogationDto.From(derogation);
    }
}
